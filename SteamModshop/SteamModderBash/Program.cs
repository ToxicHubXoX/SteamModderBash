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
    static string authorityCode;
    static string settingPath = AppDomain.CurrentDomain.BaseDirectory + "config.txt";
    static bool SDKmode = false;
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
        Option<string> authOption = new("--auth", "-a")
        {
            Description = "To set the authority code in this time command running. (not complete)"
        };
        Option<bool> SDKOption = new("--SDK", "-S")
        {
            Description = "To use the steamSDK to complete command that by Steam Client. (not complete)"
        };

        Option<string> appOption = new("--app", "-a")
        {
            Description = "To specify the id of a app in command"
        };
        Option<string> pathOption = new("--path", "-P")
        {
            Description = "To set the saving path of your mod"
        };
        Option<string> relyOption = new("--rely", "-r")
        {
            Description = "To specify mods of your mod rely on",
            Required = true,
            AllowMultipleArgumentsPerToken = true
        };
        Option<FileInfo> discribeOption = new("--discribe", "-d")
        {
            Description = "To set a simple discribe of your mod",
        };
        Option<FileInfo> uploadSettingOption = new("--upload-setting", "-u")
        {
            Description = "Using a upload setting file to upload your mod more detail",
        };

        Option<string> modOption = new("--mod", "-m")
        {
            Description = "To specify the id of a mod in command",
        };
        Option<bool> infoOption = new("--info", "-i")
        {
            Description = "",
        };
        

        rootCommand.Options.Add(SettingOption);
        rootCommand.Options.Add(userOption);
        rootCommand.Options.Add(passwordOption);
        rootCommand.Options.Add(SDKOption);

        Command setCommand = new("set", "To set the property values of default setting.");
        Command uploadCommand = new("upload", "To upload the selected local project file.") { pathOption, relyOption, discribeOption, uploadSettingOption };
        uploadCommand.Aliases.Add("update");
        Command downloadCommand = new("download", "To download the mod that you specified. (not complete)") { modOption, pathOption };
        Command workshopCommand = new("workshop", "To check existing info about you in the worksop you specified. (not complete)") { appOption, modOption, infoOption };

        setCommand.SetAction(parseResult =>
        {
        });
        uploadCommand.SetAction(parseResult =>
        {
            //login setting
            if (parseResult.GetValue(SDKOption)) SDKmode = parseResult.GetValue(SDKOption);
            if (parseResult.GetValue(userOption) != null && parseResult.GetValue(passwordOption) != null) 
            { username = parseResult.GetValue(userOption); password = parseResult.GetValue(passwordOption); }
            if (parseResult.GetValue(authOption) != null)
            { authorityCode = parseResult.GetValue(authOption); }
            if (EnvCheck(parseResult, SettingOption) == false) ReadSettingFile(settingPath);

        });
        downloadCommand.SetAction(parseResult =>
        {
            //login setting
            if (parseResult.GetValue(SDKOption)) SDKmode = parseResult.GetValue(SDKOption);
            if (parseResult.GetValue(userOption) != null && parseResult.GetValue(passwordOption) != null)
            { username = parseResult.GetValue(userOption); password = parseResult.GetValue(passwordOption); }
            if (parseResult.GetValue(authOption) != null)
            { authorityCode = parseResult.GetValue(authOption); }
            if (EnvCheck(parseResult, SettingOption) == false) ReadSettingFile(settingPath);

        });
        workshopCommand.SetAction(parseResult =>
        {
            //login setting
            if (parseResult.GetValue(SDKOption)) SDKmode = parseResult.GetValue(SDKOption);
            if (parseResult.GetValue(userOption) != null && parseResult.GetValue(passwordOption) != null)
            { username = parseResult.GetValue(userOption); password = parseResult.GetValue(passwordOption); }
            if (parseResult.GetValue(authOption) != null)
            { authorityCode = parseResult.GetValue(authOption); }
            if (EnvCheck(parseResult, SettingOption) == false) ReadSettingFile(settingPath);

        });

        rootCommand.Subcommands.Add(setCommand);
        rootCommand.Subcommands.Add(uploadCommand);
        rootCommand.Subcommands.Add(downloadCommand);
        rootCommand.Subcommands.Add(workshopCommand);
        


        ParseResult parseResult = rootCommand.Parse(args);

        return parseResult.Invoke();
    }
    static bool EnvCheck(ParseResult parseResult, Option<FileInfo> SettingOption)
    {
        FileInfo extS = parseResult.GetValue(SettingOption);
        if (extS != null) settingPath = extS.FullName;
        return Directory.Exists(settingPath);
    }
    static void CommandSet()
    {

    }
    static void steamLogin()
    {

    }
    static void ReadSettingFile(string file)
    {
        string[] settings = File.ReadAllLines(file);

        foreach (string s in settings) configure(s);
    }
    static void configure(string setting)
    {
        if (setting.Length < 3) return;
        string[] config = setting.Split('=');
        if (config[0] == "username") { username = config[1]; return; }
        if (config[0] == "password") { password = config[1]; return; }
        if (config[0] == "auth") { authorityCode = config[1]; return; }
        return;
    }
}

