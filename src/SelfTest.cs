using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace NightExpeditions
{
    // In Night Expeditions' window of the debug panel (F9, Modding Panel, Night Expeditions...), "run self-tests" checks
    // the customer rumours in a loaded save, and "check today's roll" looks at the real day's map cards. Results go to the
    // F8 console and Player.log, one line per check, led by the number the check has in docs/self-tests.md. "send the food
    // thief tomorrow" only queues that customer, for trying the Commissary offer by hand.
    //
    // The first button plays days that never happen: it marks the areas as not rolled, runs the story's small-talk entries
    // as a customer's visit would, and reads the map cards that come up. For that it changes the three standings the cards
    // depend on, which areas are unlocked, and the day's cards and counters, all inside one frame, and puts every one of
    // them back before it returns.
    internal static class SelfTest
    {
        public const string Prefix = "[Self-test] ";

        private const string RunButton = "run self-tests";
        private const string RollButton = "check today's roll";
        private const string ThiefButton = "send the food thief tomorrow";
        // Before each button's text when it is in the Modding panel itself, among other mods' buttons.
        private const string PanelPrefix = "Night Expeditions: ";

        private const string Provider = "expedition_framework";
        private const string StoryFile = "ZohFramework/main.zoh";
        private static readonly string[] Moments = { "arrive", "done", "dismiss" };
        // A moment named with this ending in the header's "at" map runs the plain moment's entry, and Zoh Framework
        // lets it talk only after a deal with the customer.
        private const string AfterDealSuffix = "_after_deal";
        private static readonly string[] Verbs = { "ef.rumour", "ef.tell", "ef.remember" };
        // The list the header's smalltalk "customers" names (ZohFramework/customer_lists.txt): the regular customers
        // without the tourists, who are passing through and have no word of the night routes.
        private const string CustomerList = "locals";
        // What a Zoh Framework without customer lists warns when the header names customers.
        private const string UnknownCustomersKey = "unknown key \"customers\"";
        private static readonly string[] Tourists = { "cluelessTouristBuyer", "touristJunkSouvenirBuyer", "touristWeaponSouvenirBuyer" };
        private const string LeadPrefix = "rumour_lead_";
        // How many lead-ins each moment has: rumour_lead_<moment>_1 to _5. The story rolls 1 to 5 itself; the number is
        // repeated here, not read from the story, because the test has to notice a roll that goes past the lines the CSV
        // has. tools/rumour_keys.py checks that the story, the CSV and this constant agree.
        private const int LeadIns = 5;
        private const string StandingSlotPrefix = "word_";

        private const int BaselineDays = 100;
        private const int GateDays = 30;
        private const int MaxTalksPerDay = 16;
        private const int MaxProblems = 5;

        // The most cards an area shows a day (intel_max in areas.json), and how many it shows on average at a standing of
        // 0: the boss rumour on half the days plus 0.85 room tips, less the Sump's one day in ten with three, plus the
        // keypad card on a quarter of the days that still have room for it (Sump 0.575 of days, Annex and Foundry 0.9).
        private static readonly Dictionary<string, int> Caps = new Dictionary<string, int> { { "ne_sump", 2 }, { "ne_annex", 3 }, { "ne_foundry", 3 } };
        private static readonly Dictionary<string, double> Means = new Dictionary<string, double> { { "ne_sump", 1.39 }, { "ne_annex", 1.58 }, { "ne_foundry", 1.58 } };
        private const double MeanTolerance = 0.35;

        // The standing cards: which area and slot, and the standing that brings each up.
        private static readonly string[] SecurityCards = { "ne_annex/word_security" };
        private static readonly string[] BlackMarketCards = { "ne_sump/word_black", "ne_annex/word_black", "ne_foundry/word_black" };
        private static readonly string[] LowerLevelCards = { "ne_sump/word_lower" };
        private const double Past = 50;
        private const double Short = 49;

        // The moments whose entries the story header's "at" map uses, as Zoh Framework registered it, with done_after_deal
        // and dismiss_after_deal counted as done and dismiss. The simulated days talk at these and no others, so the test
        // follows the header instead of failing when the map is edited. The percents play no part in those days: every
        // talk is run, which is how each entry gets heard often enough to check.
        private static List<string> offered = Moments.ToList();

        private static int passed;
        private static int failed;
        private static int skipped;

#if SELFTEST
        public static void Register(ExpeditionFramework.Api.IExpeditionRegistrar registrar)
        {
            registrar.AddDebugAction(RunButton, Run);
            registrar.AddDebugAction(RollButton, CheckTodaysRoll);
            registrar.AddDebugAction(ThiefButton, SendThief);
        }
#endif

        public static void RegisterInPanel()
        {
            ModHelper.AddDebugFunction(ModEntry.ModId, ModHelper.DEBUG_CATEGORY_MODDING, PanelPrefix + RunButton, Run);
            ModHelper.AddDebugFunction(ModEntry.ModId, ModHelper.DEBUG_CATEGORY_MODDING, PanelPrefix + RollButton, CheckTodaysRoll);
            ModHelper.AddDebugFunction(ModEntry.ModId, ModHelper.DEBUG_CATEGORY_MODDING, PanelPrefix + ThiefButton, SendThief);
        }

        // Queues the vanilla food thief for the next day's line (the game's own future-customer queue; from the morning it
        // counts the day after), so the Commissary offer can be tried without waiting on the thief's own visits. It queues
        // a customer rather than writing the booking: the offer's gates are the story's own variables, and the booked
        // night is pack memory that this mod does not write by hand.
        private static void SendThief()
        {
            if (!PlayerStore.HasInstance)
            {
                ModEntry.Log.Warning(Prefix + "Load a save first.");
                return;
            }
            // QueueFuturClient appends whatever it is given, so a second press would queue the thief twice.
            List<string> queued = PlayerStore.Instance.futurStoreClientIdQueue;
            if (queued != null && queued.Contains("foodThief"))
            {
                ModEntry.Log.Log(Prefix + "The food thief is already queued.");
                return;
            }
            PlayerStore.Instance.QueueFuturClient("foodThief", 1);
            ModEntry.Log.Log(Prefix + "The food thief is queued for the next day.");
        }

        public static void Unregister()
        {
            ModHelper.RemoveDebugFunctions(ModEntry.ModId);
        }

        private static bool Ready()
        {
            if (!PlayerStore.HasInstance || StoreStation.Instance == null)
            {
                ModEntry.Log.Warning(Prefix + "Load a save first.");
                return false;
            }
            if (ModHelper.IsOutsideStore())
            {
                ModEntry.Log.Warning(Prefix + "Run it in the store, not on a night out.");
                return false;
            }
            passed = failed = skipped = 0;
            return true;
        }

        private static void Run()
        {
            if (!Ready())
            {
                return;
            }
            Stopwatch watch = Stopwatch.StartNew();
            ModEntry.Log.Log(Prefix + "Started. Use a test save: the test plays simulated days on this one and puts its state back afterwards.");
            try
            {
                CheckStory();
                NightPack pack = ReadPack();
                if (pack != null)
                {
                    CheckLines(pack);
                    CheckDays(pack);
                }
            }
            catch (Exception e)
            {
                Fail("--", "the self-test ran to its end", Describe(e));
            }
            Finish(" in " + watch.ElapsedMilliseconds + " ms");
        }

        private static void Finish(string timing)
        {
            string summary = $"{passed} passed, {failed} failed, {skipped} skipped";
            if (failed > 0)
            {
                ModEntry.Log.Warning($"{Prefix}Finished{timing}: {summary}.");
            }
            else
            {
                ModEntry.Log.Log($"{Prefix}Finished{timing}: {summary}.");
            }
            StoreUIManager.Instance?.Notify("Night Expeditions self-tests: " + summary + ". Details are in the game log.");
        }

        private static NightPack ReadPack()
        {
            try
            {
                return NightPack.Read();
            }
            catch (Exception e)
            {
                Fail("--", "read " + NightPack.AreasFile + " and the pack's map cards", Describe(e));
                return null;
            }
        }

        // 28: what Zoh Framework made of the story.

        private static void CheckStory()
        {
            if (!ZohStory.Running)
            {
                Skip("28", "the story is registered with its small talk and verbs", "Zoh Framework is not running");
                return;
            }
            ZohStory.Offer offer = null;
            // False once the tourist check finds a Zoh Framework without customer lists. That version reads only "at" from
            // the smalltalk header, so its load line names no customers and it warns about the "customers" key once.
            bool customerLists = true;
            Check("28", "the story offers small talk", () =>
            {
                offer = ZohStory.SmallTalkOffer(ModEntry.ModId);
                return offer == null ? "the story offers no small talk (it is not registered, or did not load)" : null;
            });
            if (offer != null)
            {
                // Any "at" map passes as long as every name in it runs one of the story's entries: the map is the
                // story's setting, and the line says what it is. No moment or percent is expected here by name, so
                // tuning the header needs no change to this test.
                List<string> strange = offer.At.Where(name => !Moments.Contains(EntryMoment(name))).ToList();
                Report("28", "small talk is " + Describe(offer) + " (" + WhenTold(offer.At) + ")", offer.At.Count > 0 && strange.Count == 0,
                    strange.Count > 0 ? "no entry for " + string.Join(", ", strange) : "no moment is on");
                ZohStory.Offer shown = offer;
                Check("28", "that is what the header of " + StoryFile + " says", () =>
                {
                    Dictionary<string, int> header = HeaderAt();
                    bool same = header.Count == shown.Percent.Count && header.All(pair => shown.Percent.TryGetValue(pair.Key, out int percent) && percent == pair.Value);
                    return same ? null : "the header says " + string.Join(", ", header.Select(pair => pair.Key + " " + pair.Value + "%"));
                });
#if SELFTEST
                customerLists = CheckCustomers();
#endif
            }
            Check("28", $"the story uses {Provider} and has the verbs {string.Join(", ", Verbs)}", () =>
            {
                List<string> uses = ZohStory.Uses(ModEntry.ModId);
                if (uses == null)
                {
                    return "the story is not registered with Zoh Framework";
                }
                List<string> verbs = ZohStory.Verbs(ModEntry.ModId) ?? new List<string>();
                return uses.SequenceEqual(new[] { Provider }) && Verbs.All(verbs.Contains) ? null
                    : $"uses: {string.Join(", ", uses)}; verbs: {string.Join(", ", verbs)}";
            });

            IReadOnlyList<LoadLog.Line> lines = LoadLog.Lines;
            string loaded = lines.Select(l => l.Text).LastOrDefault(t => t.Contains("Story mod " + ModEntry.ModId + ": ") && t.Contains(" scenes"));
            if (loaded == null)
            {
                Skip("28", "the load log line", "Zoh Framework registered the story before this mod was enabled, so the line was not seen; the two checks above read the same facts");
            }
            else
            {
                string verbs = "C# verbs: " + string.Join(", ", Verbs);
                bool hasVerbs = loaded.Contains(verbs) || lines.Any(l => l.Text.Contains("provider " + Provider + " loaded, C# verbs now: " + string.Join(", ", Verbs)));
                bool ok = loaded.Contains(": 0 scenes") && loaded.Contains("uses: " + Provider) && hasVerbs
                    && offer != null && loaded.Contains("small talk " + Describe(offer) + (customerLists ? " (customers: " + CustomerList + ")" : ""));
                Report("28", "the load log line says 0 scenes, uses, small talk with its customers, and verbs", ok, loaded);
            }
            List<LoadLog.Line> warned = lines.Where(l => l.Type != LogType.Log || l.Text.Contains("invalid_syntax") || l.Text.Contains("missing_required_verb") || l.Text.Contains("has no customers")).ToList();
            List<string> bad = warned.Where(l => customerLists || !l.Text.Contains(UnknownCustomersKey)).Select(l => Short200(l.Text)).ToList();
            string noWarning = $"no warning has named this mod since it was enabled ({lines.Count} log lines seen)";
            if (bad.Count == 0 && warned.Count > 0)
            {
                Skip("28", noWarning, "Zoh Framework has no customer lists (older version) and warns that the header's \"customers\" is unknown");
            }
            else
            {
                Report("28", noWarning, bad.Count == 0, bad.Count + " warnings: " + string.Join(" | ", bad.Take(MaxProblems)));
            }
        }

#if SELFTEST
        // Who Zoh Framework may roll for the story must be every regular customer but the tourists. The expected set is
        // the live registry minus the tourists, not a fixed count, so a regular customer another mod adds is expected to
        // pass rumours on as well. Returns false when Zoh Framework has no customer lists. Only a self-test build has
        // this check, since the lookups it calls are left out of the release DLL (see ZohStory).
        private static bool CheckCustomers()
        {
            List<string> customers;
            List<string> regular;
            try
            {
                customers = ZohStory.SmallTalkCustomers(ModEntry.ModId);
                regular = ZohStory.RegularCustomers();
            }
            catch (NotSupportedException)
            {
                Skip("28", "tourists pass no rumour on", "Zoh Framework has no customer lists (older version): every regular customer tells rumours");
                return false;
            }
            catch (Exception e)
            {
                Fail("28", "tourists pass no rumour on", Describe(e));
                return true;
            }
            if (customers == null)
            {
                Fail("28", "tourists pass no rumour on", "Zoh Framework has no customers for the story's small talk");
                return true;
            }
            List<string> expected = regular.Except(Tourists).ToList();
            List<string> problems = new List<string>();
            List<string> tourists = customers.Intersect(Tourists).ToList();
            List<string> left = expected.Except(customers).ToList();
            List<string> extra = customers.Except(expected).Except(Tourists).ToList();
            if (tourists.Count > 0)
            {
                problems.Add("tourists inside: " + string.Join(", ", tourists));
            }
            if (left.Count > 0)
            {
                problems.Add("regular customers left out: " + string.Join(", ", left.Take(MaxProblems * 2)));
            }
            if (extra.Count > 0)
            {
                problems.Add("not regular customers: " + string.Join(", ", extra.Take(MaxProblems * 2)));
            }
            Report("28", $"tourists pass no rumour on ({string.Join(", ", Tourists)} are outside the story's {customers.Count} customers) and every other regular customer may",
                problems.Count == 0, string.Join("; ", problems));
            return true;
        }
#endif

        // 29: every line a customer can say has text in the current language.

        private static void CheckLines(NightPack pack)
        {
            List<string> keys = Moments.SelectMany(LeadKeys).Concat(pack.RumourKeys()).ToList();
            List<string> missing = keys.Where(key => !HasText(key)).ToList();
            Report("29", $"every rumour line and lead-in has text in the current language ({keys.Count} keys)", missing.Count == 0,
                missing.Count + " missing: " + string.Join(", ", missing.Take(MaxProblems * 2)));
        }

        // The percents the story file's header gives in its "at" map, without the moments it turns off with 0. Read from
        // the file as text: the framework's own reading is what check 28 compares this with, so it cannot be the source.
        private static Dictionary<string, int> HeaderAt()
        {
            string story = ModHelper.ReadModFileText(ModEntry.ModId, StoryFile);
            int end = story.IndexOf("===", StringComparison.Ordinal);
            string header = end < 0 ? story : story.Substring(0, end);
            System.Text.RegularExpressions.Match line = System.Text.RegularExpressions.Regex.Match(header, @"^smalltalk:.*""at""\s*:\s*\{([^}]*)\}", System.Text.RegularExpressions.RegexOptions.Multiline);
            if (!line.Success)
            {
                throw new InvalidOperationException("the header has no smalltalk line with an \"at\" map");
            }
            Dictionary<string, int> at = new Dictionary<string, int>();
            foreach (System.Text.RegularExpressions.Match pair in System.Text.RegularExpressions.Regex.Matches(line.Groups[1].Value, @"""(\w+)""\s*:\s*(\d+)"))
            {
                int percent = int.Parse(pair.Groups[2].Value);
                if (percent > 0)
                {
                    at[pair.Groups[1].Value] = percent;
                }
            }
            return at;
        }

        // The moment whose entry a name in the "at" map runs: done for done_after_deal, the name itself otherwise.
        private static string EntryMoment(string name)
        {
            return name.EndsWith(AfterDealSuffix, StringComparison.Ordinal) ? name.Substring(0, name.Length - AfterDealSuffix.Length) : name;
        }

        private static string WhenTold(IReadOnlyCollection<string> at)
        {
            int conditional = at.Count(name => name.EndsWith(AfterDealSuffix, StringComparison.Ordinal));
            return conditional == 0 ? "rumours at any time" : conditional == at.Count ? "rumours only after a deal" : "some rumours only after a deal";
        }

        // Zoh Framework's wording for a small-talk setting, repeated because the load line is compared as text.
        private static string Describe(ZohStory.Offer offer)
        {
            return string.Join(", ", offer.At.Select(name => name + " " + offer.Percent[name] + "%"));
        }

        // Check 28 reports a story that is missing or fails to answer; here that case falls back to all three moments
        // so the simulated days still run and show what the entries do.
        private static List<string> OfferedMoments()
        {
            try
            {
                ZohStory.Offer offer = ZohStory.SmallTalkOffer(ModEntry.ModId);
                List<string> at = offer == null ? null : Moments.Where(m => offer.At.Any(name => EntryMoment(name) == m)).ToList();
                return at != null && at.Count > 0 ? at : Moments.ToList();
            }
            catch (Exception)
            {
                return Moments.ToList();
            }
        }

        private static IEnumerable<string> LeadKeys(string moment)
        {
            return Enumerable.Range(1, LeadIns).Select(n => LeadPrefix + moment + "_" + n);
        }

        private static bool HasText(string key)
        {
            string text = ModHelper.GetLocalized(ModEntry.ModId, key);
            return !string.IsNullOrWhiteSpace(text) && text != key;
        }

        // 29 to 34: simulated days.

        private static void CheckDays(NightPack pack)
        {
            bool told = ZohStory.Running;
            offered = told ? OfferedMoments() : Moments.ToList();
            NightPack.Saved saved = pack.Save();
            Standing standing = Standing.Read();
            Tallies all = new Tallies();
            try
            {
                bool open = pack.SetUnlocked(true);
                standing?.Set(0, 0, 0);
                Days plain = RunDays(pack, BaselineDays, told, all);
                CheckStandings(pack, told, standing, open, plain, all);
                if (told)
                {
                    CheckSumpOnly(pack, standing, all);
                    Report("29", $"the day's roll puts up no rumour cards ({all.Days} simulated days)", all.Roll);
                    Report("29", "a talk is one of the moment's lead-ins, then one rumour line with text", all.Lines);
                    Report("29", "the rumour's card is on its area's map card, naming the same pick", all.Cards);
                    Report("29", "once the day's rumours are spent nobody else talks", all.Quiet);
                    List<string> silent = offered.Where(m => plain.SaidAt[m] == 0).ToList();
                    Report("30", "each moment the header offers tells rumours (" + string.Join(", ", offered.Select(m => m + " " + plain.SaidAt[m])) + "), one lead-in and one rumour each",
                        silent.Count == 0 && all.Lines.Ok, silent.Count > 0 ? "nothing was ever said at " + string.Join(", ", silent) : all.Lines.Problem);
                    // Counted over every simulated day rather than the baseline alone: with a hundred or more talks a
                    // moment, a lead-in that never comes up means the roll cannot reach it, not bad luck.
                    List<string> unheard = offered.SelectMany(LeadKeys).Where(key => !all.Leads.Contains(key)).ToList();
                    Report("30", $"each of those moments opens with every one of its {LeadIns} lead-ins over the simulated days", unheard.Count == 0,
                        "never said: " + string.Join(", ", unheard));
                    Skip("32", "without Zoh Framework the cards roll with the day", "Zoh Framework is running; disable it in the Mods menu, restart the game and press this button again");
                }
                else
                {
                    Skip("29", "customers tell the rumours", "Zoh Framework is not running");
                    Skip("30", "each moment's entry tells rumours", "Zoh Framework is not running");
                    int rolled = plain.Total.Values.Sum();
                    Report("32", $"without Zoh Framework the cards roll with the day ({rolled} cards in {BaselineDays} simulated days)", rolled > 0,
                        "no card came up (was \"claim intel\" in Night Expeditions' debug window pressed this session?)");
                    Skip("33", "with only the first area unlocked no rumour names the others", "Zoh Framework is not running");
                }
                CheckCounts(pack, standing != null && open, plain, all);
            }
            catch (Exception e)
            {
                Fail("--", "simulated days", Describe(e));
            }
            finally
            {
                standing?.Restore();
                pack.Restore(saved);
            }
            Report("--", "the day's cards, the intel counters, the unlocks and the standings are back as they were",
                pack.Save().Same(saved) && (standing == null || standing.Unchanged()), "the save differs from before the test; reload it without saving");
        }

        // 31: a standing card comes up only past its standing, and only for its own faction.
        private static void CheckStandings(NightPack pack, bool told, Standing standing, bool open, Days plain, Tallies all)
        {
            string how = told ? "told" : "rolled";
            if (standing == null || !open)
            {
                Skip("31", "standing cards are " + how + " only past their standing",
                    standing == null ? "this save lacks one of the three factions" : "the test could not unlock every area");
                return;
            }
            Gate(plain, "at a standing of 0 no standing card is " + how, new string[0]);
            standing.Set(-Short, Short, Short);
            Gate(RunDays(pack, GateDays, told, all), $"at security -{Short}, black market {Short} and lower level {Short} no standing card is {how}", new string[0]);
            standing.Set(-Past, 0, 0);
            Gate(RunDays(pack, GateDays, told, all), $"at security -{Past} only the Annex sweep is {how}", SecurityCards);
            standing.Set(0, Past, 0);
            Gate(RunDays(pack, GateDays, told, all), $"at black market {Past} only the peddler asking after you is {how}, in every area", BlackMarketCards);
            standing.Set(0, 0, Past);
            Gate(RunDays(pack, GateDays, told, all), $"at lower level {Past} only the Sump stranger who knows you is {how}", LowerLevelCards);
            standing.Set(0, 0, 0);
        }

        private static void Gate(Days days, string name, string[] expected)
        {
            List<string> seen = days.Seen.Where(pair => pair.Contains("/" + StandingSlotPrefix)).OrderBy(pair => pair, StringComparer.Ordinal).ToList();
            bool ok = seen.SequenceEqual(expected.OrderBy(pair => pair, StringComparer.Ordinal));
            Report("31", name, ok, "came up: " + (seen.Count == 0 ? "none" : string.Join(", ", seen)));
        }

        // 34: never more cards than an area's limit, and at a standing of 0 about as many a day as the day's roll gives.
        private static void CheckCounts(NightPack pack, bool comparable, Days plain, Tallies all)
        {
            Report("34", $"no area shows more cards a day than its limit ({string.Join(", ", Caps.Select(c => c.Key + " " + c.Value))}; {all.Days} simulated days)", all.Caps);
            if (!comparable)
            {
                Skip("34", "cards a day at a standing of 0", "the test could not set the standings to 0 and unlock every area");
                return;
            }
            List<string> measured = new List<string>();
            bool near = true;
            foreach (NightPack.Area area in pack.Areas.Where(a => Means.ContainsKey(a.Id)))
            {
                double mean = plain.Total[area.Id] / (double)BaselineDays;
                near &= Math.Abs(mean - Means[area.Id]) <= MeanTolerance;
                measured.Add($"{area.Id} {mean:0.00} (expected about {Means[area.Id]:0.00})");
            }
            string list = string.Join(", ", measured);
            Report("34", "cards a day at a standing of 0: " + list, near, "more than " + MeanTolerance + " away from the expected mean");
        }

        // 33: with every later area locked, rumours only name the first.
        private static void CheckSumpOnly(NightPack pack, Standing standing, Tallies all)
        {
            const string name = "with only the first area unlocked no rumour names the others";
            if (!pack.SetUnlocked(false))
            {
                Skip("33", name, "the test could not lock the later areas");
                return;
            }
            // Past every standing, so the standing cards of the locked areas would be told too if anything let them.
            standing?.Set(-Past, Past, Past);
            Days days = RunDays(pack, GateDays, true, all);
            List<string> locked = pack.Areas.Where(a => a.UnlockedBy != null).Select(a => a.Id).ToList();
            int strays = locked.Sum(id => days.Total[id]);
            int own = days.Total.Values.Sum() - strays;
            Report("33", $"{name} ({own} rumours in {GateDays} simulated days)", strays == 0 && own > 0,
                strays > 0 ? strays + " rumours named " + string.Join(" or ", locked) : "no rumour was told at all");
        }

        // What one stretch of simulated days showed: cards per area, talks that had a rumour per moment, and every
        // area/slot pair that came up.
        private sealed class Days
        {
            public readonly Dictionary<string, int> Total = new Dictionary<string, int>();
            public readonly Dictionary<string, int> SaidAt = new Dictionary<string, int>();
            public readonly HashSet<string> Seen = new HashSet<string>();
        }

        // The checks made on every simulated day, added up over all of them.
        private sealed class Tallies
        {
            public int Days;
            public readonly Tally Roll = new Tally();
            public readonly Tally Lines = new Tally();
            public readonly Tally Cards = new Tally();
            public readonly Tally Quiet = new Tally();
            public readonly Tally Caps = new Tally();
            public readonly HashSet<string> Leads = new HashSet<string>();
        }

        // Plays days one after another. With told, the pack's told cards come from customers: the roll must put none of them
        // up, though it still puts up a paper card while its story is in the game's paper. Then talks run at the offered
        // moments in turn until every one of them in a row has nothing to say. Without it, the day's cards are the ones the
        // roll lets start, which is what the game's new-day pass asks each card.
        private static Days RunDays(NightPack pack, int count, bool told, Tallies all)
        {
            Days days = new Days();
            foreach (NightPack.Area area in pack.Areas)
            {
                days.Total[area.Id] = 0;
            }
            foreach (string moment in Moments)
            {
                days.SaidAt[moment] = 0;
            }
            for (int day = 0; day < count; day++, all.Days++)
            {
                pack.StartDay();
                Dictionary<string, int> today = pack.Areas.ToDictionary(a => a.Id, a => 0);
                List<NightPack.Area> open = pack.Areas.Where(a => a.Discovered).ToList();
                foreach (NightPack.Card card in open.SelectMany(a => a.Cards))
                {
                    if (card.Definition.canStart == null || !card.Definition.canStart())
                    {
                        continue;
                    }
                    if (told)
                    {
                        if (card.Told)
                        {
                            all.Roll.Fail($"{card.Id} came up at the roll");
                        }
                    }
                    else
                    {
                        today[card.Area.Id]++;
                        days.Seen.Add(card.Area.Id + "/" + card.Slot);
                    }
                }
                if (told)
                {
                    foreach (NightPack.Card card in open.SelectMany(a => a.Cards).Where(c => c.Told && c.Area.State.GetCounter(c.PickCounter) != 0))
                    {
                        all.Roll.Fail($"the roll picked for {card.Id}");
                    }
                    all.Roll.Pass();
                    Talk(pack, day, days, today, all);
                }
                foreach (NightPack.Area area in pack.Areas)
                {
                    days.Total[area.Id] += today[area.Id];
                    if (Caps.TryGetValue(area.Id, out int cap) && today[area.Id] > cap)
                    {
                        all.Caps.Fail($"{today[area.Id]} cards in {area.Id} on one day");
                    }
                }
                all.Caps.Pass();
            }
            return days;
        }

        private static void Talk(NightPack pack, int day, Days days, Dictionary<string, int> today, Tallies all)
        {
            int quiet = 0;
            for (int talk = 0; talk < MaxTalksPerDay && quiet < offered.Count; talk++)
            {
                string moment = offered[(day + talk) % offered.Count];
                HashSet<string> before = new HashSet<string>(pack.CardsUp().Select(c => c.Id));
                List<string> lines = ZohStory.Talk(ModEntry.ModId, moment);
                List<NightPack.Card> added = pack.CardsUp().Where(c => !before.Contains(c.Id)).ToList();
                if (lines.Count == 0)
                {
                    quiet++;
                    if (added.Count > 0)
                    {
                        all.Cards.Fail($"{added[0].Id} came up with nothing said at {moment}");
                    }
                    continue;
                }
                if (quiet > 0)
                {
                    all.Quiet.Fail($"a talk at {moment} had a rumour after {quiet} had none");
                }
                days.SaidAt[moment]++;
                Heard(pack, moment, lines, added, days, today, all);
            }
            if (quiet < offered.Count)
            {
                all.Quiet.Fail($"customers still had rumours after {MaxTalksPerDay} talks in one day");
            }
            else
            {
                all.Quiet.Pass();
            }
        }

        private static void Heard(NightPack pack, string moment, List<string> lines, List<NightPack.Card> added, Days days, Dictionary<string, int> today, Tallies all)
        {
            string key = lines[lines.Count - 1];
            if (lines.Count != 2 || !LeadKeys(moment).Contains(lines[0]) || !lines.All(HasText))
            {
                all.Lines.Fail($"at {moment}: said {string.Join(" + ", lines)}");
            }
            else
            {
                all.Leads.Add(lines[0]);
            }
            if (!pack.TryParseRumour(key, out NightPack.Area area, out NightPack.Slot slot, out string pick))
            {
                all.Lines.Fail($"at {moment}: {key} names no area, slot and pick of this pack");
                return;
            }
            if (!area.Discovered)
            {
                all.Lines.Fail($"at {moment}: {key} names an area that is not unlocked");
            }
            all.Lines.Pass();
            today[area.Id]++;
            days.Seen.Add(area.Id + "/" + slot.Id);

            if (added.Count != 1 || added[0].Area != area || added[0].Slot != slot.Id)
            {
                all.Cards.Fail($"at {moment}: {key} put up {(added.Count == 0 ? "no card" : string.Join(", ", added.Select(c => c.Id)))}");
                return;
            }
            int position = area.State.GetCounter(added[0].PickCounter) - 1;
            List<string> pool = area.PoolOf(slot);
            if (position < 0 || position >= pool.Count || pool[position] != pick)
            {
                all.Cards.Fail($"at {moment}: {key} put up {added[0].Id} naming {(position >= 0 && position < pool.Count ? pool[position] : "nothing")}");
                return;
            }
            all.Cards.Pass();
        }

        // The second button: the real day.

        // Pressed after a new day starts and before the first customer talks: with Zoh Framework telling the rumours, the
        // day's roll must have put none of this pack's told cards on the map. A paper card may be up: the roll puts it up
        // while its story is in the game's paper. The log lines list every card up. Changes nothing.
        private static void CheckTodaysRoll()
        {
            if (!Ready())
            {
                return;
            }
            NightPack pack = ReadPack();
            if (pack == null)
            {
                Finish("");
                return;
            }
            const string name = "the real day's roll put up no rumour cards";
            int today = StoreStation.Instance.dayCounter;
            List<NightPack.Area> open = pack.Areas.Where(a => a.Discovered).ToList();
            List<NightPack.Area> rolled = open.Where(a => a.State.GetCounter(NightPack.DayCounter) == today).ToList();
            List<NightPack.Card> shown = open.SelectMany(a => a.Cards).Where(c => ModHelper.IsAfterhourEventActive(c.Id)).ToList();
            List<NightPack.Card> up = shown.Where(c => c.Told).ToList();
            foreach (NightPack.Area area in pack.Areas)
            {
                string state = !open.Contains(area) ? "locked" : !rolled.Contains(area) ? "not rolled today" : "rolled today";
                List<string> titles = shown.Where(c => c.Area == area).Select(c => c.Slot + " (" + c.Definition.GetTitle() + ")").ToList();
                ModEntry.Log.Log($"{Prefix}day {today}, {area.Id}: {state}, cards up: {(titles.Count == 0 ? "none" : string.Join(", ", titles))}");
            }
            if (!ZohStory.Running)
            {
                Skip("29", name, "Zoh Framework is not running, so the cards roll with the day");
            }
            else if (rolled.Count == 0)
            {
                Skip("29", name, "today's intel has not been rolled yet; start a new day, or open the night map once, and press again");
            }
            else
            {
                Report("29", name, up.Count == 0, up.Count + " cards are up: " + string.Join(", ", up.Select(c => c.Id))
                    + " (a customer who has already talked today puts one up; press this before the first customer)");
            }
            Finish("");
        }

        // The three standings the pack's cards read. Set writes the value itself, with none of the perk and difficulty
        // scaling a gain or loss in play goes through.
        private sealed class Standing
        {
            private static readonly string[] Factions = { StoreReputation.FACTION_SECURITY, StoreReputation.FACTION_BLACK_MARKET, StoreReputation.FACTION_LOWER_LEVEL };

            private readonly StoreReputation[] reputations;
            private readonly double[] before;

            private Standing(StoreReputation[] reputations)
            {
                this.reputations = reputations;
                before = reputations.Select(r => r.GetReputationExact()).ToArray();
            }

            public static Standing Read()
            {
                if (PlayerStore.Instance.storeReputations == null)
                {
                    return null;
                }
                StoreReputation[] found = Factions.Select(StoreReputation.GetStoreReputation).ToArray();
                return found.Any(r => r == null) ? null : new Standing(found);
            }

            public void Set(double security, double blackMarket, double lowerLevel)
            {
                reputations[0].SetReputation(security);
                reputations[1].SetReputation(blackMarket);
                reputations[2].SetReputation(lowerLevel);
            }

            public void Restore()
            {
                for (int i = 0; i < reputations.Length; i++)
                {
                    reputations[i].SetReputation(before[i]);
                }
            }

            public bool Unchanged() => !reputations.Where((r, i) => r.GetReputationExact() != before[i]).Any();
        }

        // Many small checks behind one reported line: how many held, and the first few that did not.
        private sealed class Tally
        {
            private readonly List<string> problems = new List<string>();
            private int failures;
            private int passes;

            public bool Ok => failures == 0 && passes > 0;
            public string Problem => failures == 0 ? "nothing was checked" : failures + " failures, first: " + string.Join(" | ", problems);

            public void Pass() => passes++;

            public void Fail(string problem)
            {
                failures++;
                if (problems.Count < MaxProblems)
                {
                    problems.Add(problem);
                }
            }
        }

        private static void Check(string number, string name, Func<string> check)
        {
            string problem;
            try
            {
                problem = check();
            }
            catch (Exception e)
            {
                problem = Describe(e);
            }
            Report(number, name, problem == null, problem);
        }

        private static void Report(string number, string name, Tally tally) => Report(number, name, tally.Ok, tally.Problem);

        private static void Report(string number, string name, bool ok, string problem)
        {
            if (ok)
            {
                passed++;
                ModEntry.Log.Log($"{Prefix}PASS  {number}  {name}");
            }
            else
            {
                Fail(number, name, problem);
            }
        }

        private static void Fail(string number, string name, string problem)
        {
            failed++;
            ModEntry.Log.Warning($"{Prefix}FAIL  {number}  {name}: {problem}");
        }

        private static void Skip(string number, string name, string reason)
        {
            skipped++;
            ModEntry.Log.Log($"{Prefix}SKIP  {number}  {name}: {reason}");
        }

        private static string Describe(Exception e)
        {
            while (e is TargetInvocationException && e.InnerException != null)
            {
                e = e.InnerException;
            }
            return e.GetType().Name + ": " + e.Message;
        }

        private static string Short200(string text) => text.Length <= 200 ? text : text.Substring(0, 200) + "...";
    }
}
