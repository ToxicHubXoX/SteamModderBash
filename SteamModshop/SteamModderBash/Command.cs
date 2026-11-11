using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SteamModderBash
{
    internal class Command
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
            (new[]{"set"},new string[]{"user", "account", "focus-work", "auth"}),
            (new[]{"search"},new string[]{"app", "workshop"}),
            (new[]{"workshop"},new string[]{"app", "mod", "info"}),
            (new[]{"upload","update"},new string[]{"path", "rely", "struct", "info"}),
            (new[]{"download"},new string[]{"workshop", "mod", "path"}),
            (new[]{"-"},new string[]{"h", "m", "f", "d", "s", "M"})
        };
        public Command(string cmd,string[] args)
        {
            MatchRuleSet(cmd, args)(cmd, args);
            
        }
        private static void Exception(RunModule Emodule, string cmd=null)
        {
            Console.WriteLine("In the command "+cmd+" running,");
        }
        public static string[] MatchSubline(string[] args)
        {
            foreach (string arg in args)
            {
                if (!(arg.Contains("-") && arg.Length < 2)) continue;
                arg[1]
                switch ()
                {
                }
            }
        }
        public static Action<string, string[]> MatchRuleSet(string cmd, string[] args)
        {
            for(int i = 0; i < 6; i++)
            {
                foreach (var cmdname in RuleSet[i].cmd)
                if (cmd == cmdname)
                {
                    switch (i)
                    {
                        case 0: return Help;
                    }
                }
            }
            throw new ArgumentException("Invalidation Command");
        }
        public static void Help(string cmd, string[] args)
        {

        }
    }
}
