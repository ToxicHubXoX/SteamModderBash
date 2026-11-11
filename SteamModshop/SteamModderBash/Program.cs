// See https://aka.ms/new-console-template for more information
/*
 * Functions
 * Frist, can automaticly check all workshopable game in the lib on user's account via local file (UI Layer)
 *  needed function: getAccountLib(VDF), getWorkshopGame(SDK-UGC), checkWorlshop(SDK-UGC)
 * Second, can choose and switch any game that has openned workshop in steam (UI Layer)
 *  needed function: getGameInfo(SDK/WebAPI)
 * Third, can check user created mods of the choosed game (Bash Layer)
 *  needed function: checkUserCreatedMod(SDK-UGC)
 * Fourth, can choose and make the local file to become a viturl direct (UI-Bash Layer)
 *  needed function: chooseLocalFile(WinAPI), makeViturlDirect
 * Fifth, can upload file by the viturl direct structure and cover the appointed mod to upload (Bash Layer)
 *  needed function: updateModFIle(SDK-UGC), 
 */
//using SteamModderBash;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.Text;
using System.Text.Json.Nodes;

class Program
{
    /*
    enum EnvMode
    {
        NoSetting = 0,
        Setting = 1
    }
    static EnvMode envmode = EnvMode.NoSetting;
    */

    static RootCommand rootCommand = new("A simple command for steam modder.");
    static string username;
    static string password;
    static string authrityCode;
    static string settingPath = AppDomain.CurrentDomain.BaseDirectory + "usersetting.json";

    static int Main(string[] args)
    {

        Option<FileInfo> SettingOption = new("--setting", "-s")
        {
            Description = "To set a file path of environment in this time the command running."
        };
        Option<string> userOption = new("--user", "-u")
        {
            Description = "To set the username in this time command running."
        };
        Option<string> passwordOption = new("--password", "-p")
        {
            Description = "To set password of the user in this time command running."
        };
        Option<FileInfo> fileOption = new("--setting", "-s")
        {
            Description = "To set a file path of environment in this time the command running."
        };
        rootCommand.Options.Add(SettingOption);
        rootCommand.Options.Add(userOption);
        rootCommand.Options.Add(passwordOption);

        Command setCommand = new("set", "To set the property values of default setting.");
        Command uploadCommand = new("upload", "To upload the selected local project file.")
        {
            fileOption
        }; 
        Command downloadCommand = new("download", "set the property values of default setting.");
        rootCommand.Subcommands.Add(setCommand);

        rootCommand.SetAction(parseResult =>
        {   
            FileInfo parsedFile = parseResult.GetValue(fileOption);
            if (parsedFile != null) ReadSettingFile(parsedFile);
            return 0;
        });

        ParseResult parseResult = rootCommand.Parse(args);

        return parseResult.Invoke();
    }
    static void EnvCheck()
    {
        string programDirectory = AppDomain.CurrentDomain.BaseDirectory;

        // Scan exclusively for JSON files
        //string[] jsonFiles = Directory.GetFiles(programDirectory, "*.json", SearchOption.TopDirectoryOnly);
         if (Directory.Exists(programDirectory+ "usersetting.json")) ReadSettingFile(programDirectory + "usersetting.json");
    }
    static void CommandSet()
    {

    }
    static void ReadSettingFile(FileInfo file)
    {
        JsonNode setting = JsonNode.Parse(File.ReadAllText(file.FullName));
        setting.Options;
    }
    static void ReadSettingFile(string file)
    {
        JsonNode setting = JsonNode.Parse(File.ReadAllText(file));
    }
}

