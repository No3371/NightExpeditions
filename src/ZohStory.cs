using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace NightExpeditions
{
    // What the self-test needs from Zoh Framework, reached by reflection: this mod has no reference to it, because the
    // story works by its file alone and Zoh Framework may not be installed. Every type is named by a literal and looked up
    // in a straight line, which is the form the game's mod scanner can follow. Each call throws when Zoh Framework is
    // missing or has changed shape; the self-test reports that as a failed check.
    internal static class ZohStory
    {
        public const string FrameworkId = "zoh_framework";

        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const string EntryPrefix = "smalltalk_";
        private const int MaxSteps = 8;

        private static MethodInfo talkPump;
        private static MethodInfo next;
        private static FieldInfo stepKind;
        private static FieldInfo stepText;

        public static bool Running => ModHelper.IsModRunning(FrameworkId);

        public sealed class Offer
        {
            /// <summary>The names of the header's "at" map that are on, in Zoh Framework's order.</summary>
            public List<string> At = new List<string>();
            /// <summary>The percent of each name in At.</summary>
            public Dictionary<string, int> Percent = new Dictionary<string, int>();
        }

        /// <summary>The small talk the story of this consumer offers, or null when it offers none.</summary>
        public static Offer SmallTalkOffer(string consumer)
        {
            object offers = Type.GetType("ZohFramework.StoryRegistry, ZohFramework", true).GetMethod("SmallTalkOffers", Any).Invoke(null, null);
            FieldInfo who = Type.GetType("ZohFramework.SmallTalk+Offer, ZohFramework", true).GetField("Consumer", Any);
            FieldInfo at = Type.GetType("ZohFramework.SmallTalk+Offer, ZohFramework", true).GetField("At", Any);
            FieldInfo name = Type.GetType("ZohFramework.SmallTalk+Slot, ZohFramework", true).GetField("Name", Any);
            FieldInfo chance = Type.GetType("ZohFramework.SmallTalk+Slot, ZohFramework", true).GetField("Chance", Any);
            foreach (object offer in (IEnumerable)offers)
            {
                if ((string)who.GetValue(offer) != consumer)
                {
                    continue;
                }
                Offer found = new Offer();
                foreach (object slot in (IEnumerable)at.GetValue(offer))
                {
                    found.At.Add((string)name.GetValue(slot));
                    found.Percent[(string)name.GetValue(slot)] = (int)chance.GetValue(slot);
                }
                return found;
            }
            return null;
        }

#if SELFTEST
        // Only a self-test build has the two customer lookups below. Compiled into every build, they would add
        // reflection into Zoh Framework's customer registry to the release DLL, the one the mod ships, which never runs
        // the self-test and so never calls them.
        /// <summary>
        /// The regular customers Zoh Framework may roll for the consumer's small talk, or null when the story offers none.
        /// Throws NotSupportedException on a Zoh Framework without customer lists, which rolls every regular customer.
        /// </summary>
        public static List<string> SmallTalkCustomers(string consumer)
        {
            MethodInfo get = Type.GetType("ZohFramework.StoryRegistry, ZohFramework", true).GetMethod("SmallTalkCustomers", Any);
            if (get == null)
            {
                throw new NotSupportedException("this Zoh Framework has no customer lists");
            }
            object customers = get.Invoke(null, new object[] { consumer });
            return customers == null ? null : Strings(customers);
        }

        /// <summary>Zoh Framework's list of regular customers, the ones small talk may reach at all.</summary>
        public static List<string> RegularCustomers()
        {
            object current = Type.GetType("ZohFramework.CustomerRegistryLoader, ZohFramework", true).GetProperty("Current", Any).GetValue(null);
            return Strings(Type.GetType("ZohFramework.CustomerRegistry, ZohFramework", true).GetProperty("Ids", Any).GetValue(current));
        }
#endif

        /// <summary>The provider mods the consumer's story header lists in uses:, or null when the story is not registered.</summary>
        public static List<string> Uses(string consumer)
        {
            IDictionary uses = (IDictionary)Type.GetType("ZohFramework.StoryRegistry, ZohFramework", true).GetField("uses", Any).GetValue(null);
            return uses.Contains(consumer) ? Strings(uses[consumer]) : null;
        }

        /// <summary>The C# verbs the consumer's story can call, or null when it has none.</summary>
        public static List<string> Verbs(string consumer)
        {
            IDictionary extensions = (IDictionary)Type.GetType("ZohFramework.StoryRegistry, ZohFramework", true).GetField("extensions", Any).GetValue(null);
            if (!extensions.Contains(consumer) || extensions[consumer] == null)
            {
                return null;
            }
            return Strings(Type.GetType("ZohFramework.ExtensionSet, ZohFramework", true).GetProperty("VerbNames", Any).GetValue(extensions[consumer]));
        }

        /// <summary>
        /// Runs the story's entry for one small-talk moment the way a customer's visit does, with no customer: the entry's
        /// verbs run for real, and the text keys of the lines it would say come back in order. Empty when the story has
        /// nothing to say.
        /// </summary>
        public static List<string> Talk(string consumer, string moment)
        {
            Bind();
            List<string> said = new List<string>();
            try
            {
                // The third argument is the talking customer's id, which the story reads with /ps.customer. It is null, so
                // a simulated talk is an ordinary customer's. Passing "foodThief" was rejected: the talk's verbs run for
                // real, and when the Commissary offer's /choose is reached this loop resumes it with no answer, which is
                // not "no", so the talk would take the accept branch and book a real Commissary night in the save.
                Delegate create = (Delegate)talkPump.Invoke(null, new object[] { consumer, EntryPrefix + moment, null });
                object pump = create.DynamicInvoke();
                for (int i = 0; i < MaxSteps; i++)
                {
                    // MethodInfo.Invoke fills in no optional parameter, so both of ScenePump.Next's (the answer and the
                    // milliseconds slept) are passed, with the values a plain Next() call gives them. A count that no
                    // longer matches throws TargetParameterCountException here; tools/zoh_members.py compares the
                    // counts with Zoh Framework's source before a build reaches the game.
                    object step = next.Invoke(pump, new object[] { null, 0d });
                    string kind = stepKind.GetValue(step).ToString();
                    if (kind == "End")
                    {
                        return said;
                    }
                    said.Add(kind == "Line" ? (string)stepText.GetValue(step) : "<" + kind + ">");
                }
                said.Add("<no end after " + MaxSteps + " steps>");
                return said;
            }
            catch (TargetInvocationException ex) when (ex.InnerException != null)
            {
                throw new InvalidOperationException("small talk at " + moment + " failed: " + ex.InnerException.Message, ex.InnerException);
            }
        }

        private static void Bind()
        {
            if (stepText != null)
            {
                return;
            }
            talkPump = Type.GetType("ZohFramework.StoryRegistry, ZohFramework", true).GetMethod("TalkPump", Any);
            next = Type.GetType("ZohFramework.ScenePump, ZohFramework", true).GetMethod("Next", Any);
            stepKind = Type.GetType("ZohFramework.SceneStep, ZohFramework", true).GetField("Kind", Any);
            FieldInfo text = Type.GetType("ZohFramework.SceneStep, ZohFramework", true).GetField("Text", Any);
            if (talkPump == null || next == null || stepKind == null || text == null)
            {
                throw new InvalidOperationException("Zoh Framework has no StoryRegistry.TalkPump, ScenePump.Next or SceneStep.Kind/Text");
            }
            stepText = text;
        }

        private static List<string> Strings(object values)
        {
            List<string> list = new List<string>();
            if (values is IEnumerable many)
            {
                foreach (object value in many)
                {
                    list.Add(value?.ToString());
                }
            }
            return list;
        }
    }
}
