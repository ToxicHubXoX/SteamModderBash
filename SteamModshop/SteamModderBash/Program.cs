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
        // Common options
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
        Option<bool> SDKOption = new("--SDK", "-S")
        {
            Description = "To use the steamSDK to complete command that by Steam Client."
        };

        // upload options
        Option<string> appOption = new("--app", "-a")
        {
            Description = ""
        };
        Option<string> pathOption = new("--path", "-P")
        {
            Description = ""
        };
        Option<string> relyOption = new("--rely", "-r")
        {
            Description = "",
            Required = true,
            AllowMultipleArgumentsPerToken = true
        };
        Option<FileInfo> uploadSettingOption = new("--upload-setting", "-u")
        {
            Description = "",
        };
        Option<FileInfo> discribeOption = new("--discribe", "-d")
        {
            Description = "",
        };

        // workshop options
        Option<string> modOption = new("--mod", "-m")
        {
            Description = "",
        };
        Option<string> infoOption = new("--info", "-i")
        {
            Description = "",
        };

        rootCommand.Options.Add(SettingOption);
        rootCommand.Options.Add(userOption);
        rootCommand.Options.Add(passwordOption);
        rootCommand.Options.Add(SDKOption);

        Command setCommand = new("set", "To set the property values of default setting.");
        Command uploadCommand = new("upload", "To upload the selected local project file.");
        uploadCommand.Aliases.Add("update");
        Command downloadCommand = new("download", "To set download the mod that you specify.");
        Command workshopCommand = new("workshop", "")
        {
            appOption
        };

        rootCommand.Subcommands.Add(setCommand);
        rootCommand.Subcommands.Add(uploadCommand);
        rootCommand.Subcommands.Add(downloadCommand);
        rootCommand.Subcommands.Add(workshopCommand);


        ParseResult parseResult = rootCommand.Parse(args);

        return parseResult.Invoke();
    }
    static void EnvCheck()
    {
        string programDirectory = AppDomain.CurrentDomain.BaseDirectory;

        // Scan exclusively for JSON files
        //string[] jsonFiles = Directory.GetFiles(programDirectory, "*.json", SearchOption.TopDirectoryOnly);
         if (Directory.Exists(programDirectory+ "config.txt")) ReadSettingFile(programDirectory + "config.txt");
    }
    static void CommandSet()
    {

    }
    static void ReadSettingFile(string file)
    {
        string[] settings = File.ReadAllLines(file);

        foreach (string s in settings) configure(s);
    }
    static void configure(string setting)
    {
        string[] config = setting.Split('=');
        if (config[0] == "user") { username = config[1]; return; }
        if (config[0] == "password") { password = config[1]; return; }
        if (config[0] == "auth") { authrityCode = config[1]; return; }
        return;
    }
}

