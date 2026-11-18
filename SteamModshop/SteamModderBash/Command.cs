using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SteamModderBash
{
    internal class Command_test
    {
        private enum RunModule
        {
            None = 0,
        }
        private struct CommandEnv
        {
            public bool help;
            public string download_path;
        }
        public static readonly List<(string[] cmd, string[] act)> RuleSet = new()
        {
            (new[]{"help"},new string[]{"set", "search", "workshop", "upload", "update", "subline", "all"}),
            (new[]{"set"},new string[]{"user", "password", "auth"}),
            (new[]{"workshop"},new string[]{"app", "mod", "info"}),
            (new[]{"upload","update"},new string[]{"path", "rely", "struct", "info"}),
            (new[]{"download"},new string[]{"mod", "path"}),
            (new[]{"-"},new string[]{"h", "m", "f", "d", "s", "M"})
        };
        public static void Help(string cmd, string[] args)
        {

        }
    }
}
