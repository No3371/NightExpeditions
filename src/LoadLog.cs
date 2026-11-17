using System;
using System.Collections.Generic;
using UnityEngine;

namespace NightExpeditionsReborn
{
    // Keeps the log lines that name this mod's id, from the moment the mod is enabled, so the self-test can read what the
    // frameworks said while loading it. Reading Player.log back was the other way; it needs the files capability, which
    // a data mod has no other use for. The list is capped, and nothing reads it until the self-test button is pressed.
    internal static class LoadLog
    {
        private const int MaxLines = 200;

        public struct Line
        {
            public LogType Type;
            public string Text;
        }

        private static readonly List<Line> lines = new List<Line>();
        private static bool listening;

        public static IReadOnlyList<Line> Lines => lines;

        public static void Start()
        {
            if (listening)
            {
                return;
            }
            lines.Clear();
            Application.logMessageReceived += OnLog;
            listening = true;
        }

        public static void Stop()
        {
            if (!listening)
            {
                return;
            }
            Application.logMessageReceived -= OnLog;
            listening = false;
        }

        private static void OnLog(string condition, string stackTrace, LogType type)
        {
            if (condition == null || lines.Count >= MaxLines || condition.IndexOf(ModEntry.ModId, StringComparison.Ordinal) < 0
                || condition.IndexOf(SelfTest.Prefix, StringComparison.Ordinal) >= 0)
            {
                return;
            }
            lines.Add(new Line { Type = type, Text = condition });
        }
    }
}
