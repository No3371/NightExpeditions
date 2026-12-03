using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace NightExpeditions
{
    // The pack's areas and intel as the self-test reads them: slots and pools from areas.json, and each area's map cards
    // from the game's afterhour events. Card ids and counter names are the ones the Expedition Framework's map cards use:
    // a card is <location>_intel_<slot>_<n>, and its area's state holds ef_intel_day (the day last rolled),
    // ef_intel_<slot>_<n> (the pick's pool position + 1) and ef_intel_<slot>_budget.
    internal sealed class NightPack
    {
        public const string AreasFile = "ExpeditionFramework/areas.json";
        public const string DayCounter = "ef_intel_day";

        private const string ClearsCounter = "ef_clears";
        private const string IntelCounterPrefix = "ef_intel_";
        private const string CardInfix = "_intel_";
        private const string RumourPrefix = "rumour_";
        private const int NeverRolled = -1;

        public sealed class Slot
        {
            public string Id;
            public string Pool;
            public bool Told;
        }

        public sealed class Card
        {
            public string Id;
            public Area Area;
            public string Slot;
            public int Index;
            public AfterhourEventDefinition Definition;

            public string PickCounter => IntelCounterPrefix + Slot + "_" + Index;
            public bool Up => Area.State.FindActive(Id) != null;
            /// <summary>
            /// Whether its slot is told: with Zoh Framework, a customer puts the card up, never the day's roll. The paper
            /// cards' slots aren't told, so the roll puts them up while their story is in the game's paper, Zoh Framework or not.
            /// </summary>
            public bool Told => Area.Slots.Any(s => s.Id == Slot && s.Told);
        }

        public sealed class Area
        {
            /// <summary>The area's id without the pack prefix, as rumour keys name it.</summary>
            public string Id;
            public string LocationId;
            /// <summary>The area whose clear unlocks this one, or null.</summary>
            public Area UnlockedBy;
            public readonly List<Slot> Slots = new List<Slot>();
            public readonly Dictionary<string, List<string>> Pools = new Dictionary<string, List<string>>();
            public readonly List<Card> Cards = new List<Card>();

            public AfterhourLocationState State => PlayerStore.Instance.GetAfterhourState(LocationId);
            public bool Discovered => AfterhourLocation.Get(LocationId)?.IsDiscovered() ?? false;

            public List<string> PoolOf(Slot slot) => Pools.TryGetValue(slot.Pool, out List<string> pool) ? pool : new List<string>();
        }

        public readonly List<Area> Areas = new List<Area>();

        /// <summary>Reads the installed areas.json and matches it to the cards the game has. Throws when either is missing.</summary>
        public static NightPack Read()
        {
            JObject root = JObject.Parse(ModHelper.ReadModFileText(ModEntry.ModId, AreasFile));
            JObject templates = root["templates"] as JObject;
            NightPack pack = new NightPack();
            Dictionary<Area, string> unlockers = new Dictionary<Area, string>();
            foreach (JProperty entry in ((JObject)root["areas"]).Properties())
            {
                JObject data = (JObject)entry.Value;
                JObject template = data["extends"] != null && templates != null ? templates[(string)data["extends"]] as JObject : null;
                Area area = new Area { Id = entry.Name, LocationId = ModEntry.ModId + "_" + entry.Name };
                foreach (JToken slot in (data["intel"] ?? template?["intel"]) as JArray ?? new JArray())
                {
                    area.Slots.Add(new Slot { Id = (string)slot["id"], Pool = (string)slot["pool"], Told = (bool?)slot["told"] ?? false });
                }
                foreach (JObject pools in new[] { template?["pools"] as JObject, data["pools"] as JObject })
                {
                    if (pools == null)
                    {
                        continue;
                    }
                    foreach (JProperty pool in pools.Properties())
                    {
                        area.Pools[pool.Name] = pool.Value.Select(pick => (string)pick).ToList();
                    }
                }
                if (data["unlocked_by"] != null)
                {
                    unlockers[area] = (string)data["unlocked_by"];
                }
                string cardPrefix = area.LocationId + CardInfix;
                foreach (AfterhourEventDefinition definition in AfterhourEvents.GetAll())
                {
                    if (definition.id == null || !definition.id.StartsWith(cardPrefix, StringComparison.Ordinal))
                    {
                        continue;
                    }
                    string rest = definition.id.Substring(cardPrefix.Length);
                    int cut = rest.LastIndexOf('_');
                    if (cut > 0 && int.TryParse(rest.Substring(cut + 1), out int index))
                    {
                        area.Cards.Add(new Card { Id = definition.id, Area = area, Slot = rest.Substring(0, cut), Index = index, Definition = definition });
                    }
                }
                pack.Areas.Add(area);
            }
            foreach (KeyValuePair<Area, string> unlocker in unlockers)
            {
                unlocker.Key.UnlockedBy = pack.Areas.FirstOrDefault(a => a.Id == unlocker.Value);
            }
            if (pack.Areas.Count == 0 || pack.Areas.Any(a => a.Cards.Count == 0))
            {
                throw new InvalidOperationException("the game has no map cards for " + string.Join(", ", pack.Areas.Where(a => a.Cards.Count == 0).Select(a => a.Id))
                    + " (is the Expedition Framework enabled and the pack loaded?)");
            }
            return pack;
        }

        /// <summary>Every text key a customer can say: one per told slot and pick of each area.</summary>
        public IEnumerable<string> RumourKeys()
        {
            foreach (Area area in Areas)
            {
                foreach (Slot slot in area.Slots.Where(s => s.Told))
                {
                    foreach (string pick in area.PoolOf(slot))
                    {
                        yield return RumourPrefix + area.Id + "_" + slot.Id + "_" + pick;
                    }
                }
            }
        }

        /// <summary>Splits rumour_&lt;area&gt;_&lt;slot&gt;_&lt;pick&gt; into the area, slot and pick it names. False when it names none of this pack's.</summary>
        public bool TryParseRumour(string key, out Area area, out Slot slot, out string pick)
        {
            area = null;
            slot = null;
            pick = null;
            if (key == null || !key.StartsWith(RumourPrefix, StringComparison.Ordinal))
            {
                return false;
            }
            string rest = key.Substring(RumourPrefix.Length);
            area = Areas.Where(a => rest.StartsWith(a.Id + "_", StringComparison.Ordinal)).OrderByDescending(a => a.Id.Length).FirstOrDefault();
            if (area == null)
            {
                return false;
            }
            string afterArea = rest.Substring(area.Id.Length + 1);
            slot = area.Slots.Where(s => afterArea.StartsWith(s.Id + "_", StringComparison.Ordinal)).OrderByDescending(s => s.Id.Length).FirstOrDefault();
            if (slot == null)
            {
                return false;
            }
            pick = afterArea.Substring(slot.Id.Length + 1);
            return area.PoolOf(slot).Contains(pick);
        }

        public List<Card> CardsUp() => Areas.SelectMany(a => a.Cards).Where(c => c.Up).ToList();

        /// <summary>
        /// Makes the next read of each area's intel roll a fresh day: takes this pack's cards off the map and marks every
        /// area as not rolled, which is the state a new day starts in. The game's own new-day pass is not used because it
        /// also rolls every other location's events.
        /// </summary>
        public void StartDay()
        {
            foreach (Area area in Areas)
            {
                AfterhourLocationState state = area.State;
                state.SetCounter(DayCounter, NeverRolled);
                state.activeEvents?.RemoveAll(active => area.Cards.Any(card => card.Id == active.eventId));
            }
        }

        /// <summary>
        /// Unlocks every area (true) or locks every area that has an unlocker (false) by writing the unlocker's clear count.
        /// Returns whether the game now reports the areas that way.
        /// </summary>
        public bool SetUnlocked(bool unlocked)
        {
            foreach (Area area in Areas.Where(a => a.UnlockedBy != null))
            {
                AfterhourLocationState state = area.UnlockedBy.State;
                state.SetCounter(ClearsCounter, unlocked ? Math.Max(1, state.GetCounter(ClearsCounter)) : 0);
            }
            return Areas.All(a => a.Discovered == (unlocked || a.UnlockedBy == null));
        }

        /// <summary>What the self-test changes in the save: each area's intel and clear counters and which of its cards are up.</summary>
        public sealed class Saved
        {
            public readonly Dictionary<string, Dictionary<string, int>> Counters = new Dictionary<string, Dictionary<string, int>>();
            public readonly Dictionary<string, List<KeyValuePair<string, int>>> Events = new Dictionary<string, List<KeyValuePair<string, int>>>();

            public bool Same(Saved other)
            {
                return Counters.Keys.All(area => Counters[area].Count == other.Counters[area].Count
                        && Counters[area].All(c => other.Counters[area].TryGetValue(c.Key, out int value) && value == c.Value)
                        && Events[area].SequenceEqual(other.Events[area]));
            }
        }

        public Saved Save()
        {
            Saved saved = new Saved();
            foreach (Area area in Areas)
            {
                AfterhourLocationState state = area.State;
                saved.Counters[area.Id] = (state.counters ?? new Dictionary<string, int>()).Where(c => Kept(c.Key)).ToDictionary(c => c.Key, c => c.Value);
                saved.Events[area.Id] = (state.activeEvents ?? new List<AfterhourActiveEvent>()).Where(e => area.Cards.Any(card => card.Id == e.eventId))
                    .Select(e => new KeyValuePair<string, int>(e.eventId, e.endsOnDay)).ToList();
            }
            return saved;
        }

        /// <summary>Puts back what <see cref="Save"/> read. Cards go back on the list directly, so no start or end hook fires for them.</summary>
        public void Restore(Saved saved)
        {
            foreach (Area area in Areas)
            {
                AfterhourLocationState state = area.State;
                if (state.counters != null)
                {
                    foreach (string key in state.counters.Keys.Where(Kept).ToList())
                    {
                        state.counters.Remove(key);
                    }
                }
                foreach (KeyValuePair<string, int> counter in saved.Counters[area.Id])
                {
                    state.SetCounter(counter.Key, counter.Value);
                }
                if (state.activeEvents == null)
                {
                    state.activeEvents = new List<AfterhourActiveEvent>();
                }
                state.activeEvents.RemoveAll(active => area.Cards.Any(card => card.Id == active.eventId));
                foreach (KeyValuePair<string, int> active in saved.Events[area.Id])
                {
                    state.activeEvents.Add(new AfterhourActiveEvent { eventId = active.Key, endsOnDay = active.Value });
                }
            }
        }

        private static bool Kept(string counter) => counter == ClearsCounter || counter.StartsWith(IntelCounterPrefix, StringComparison.Ordinal);
    }
}
