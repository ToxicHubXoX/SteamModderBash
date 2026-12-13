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
using Steamworks;
using Steamworks.Ugc;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.ComponentModel;
using System.IO.MemoryMappedFiles;
using System.Threading.Tasks;

class Program
{
    // This program just need simple function, dont over design

    static RootCommand rootCommand = new("""
        A simple command for steam modder.
        
        This program just complete a few of feature, and just runing with SteamSDK.
        That mean this command require the base software and account of Steam.
        """);
    static string? username;
    static string? password;
    static string? authorityCode;
    static string settingPath = AppDomain.CurrentDomain.BaseDirectory + "config.txt";
    static int Main(string[] args)
    {
        Option<FileInfo> SettingOption = new("--setting", "-s")
        {
            Description = "To set a file path of environment in this time the command running.(not complete)",
            Required = true
        };
        Option<string> userOption = new("--user", "-u")
        {
            Description = "To set the username in this time command running.(not complete)",
            Required = true
        };
        Option<string> passwordOption = new("--password", "-p")
        {
            Description = "To set password of the user in this time command running.(not complete)",
            Required = true
        };
        Option<string> authOption = new("--auth", "-a")
        {
            Description = "To set the authority code in this time command running. (not complete)"
        };
        Option<string> IPCOption = new("--IPC", "-I")
        {
            Description = "(not complete)"
        };

        Option<uint> appOption = new("--app", "-a")
        {
            Description = "To specify the id of a app in command.",
            Required = true
        };
        Option<DirectoryInfo> pathOption = new("--path", "-P")
        {
            Description = "To set the saving path of your mod.",
            Required = true
        };
        Option<ulong[]> relyOption = new("--rely", "-r")
        {
            Description = "To specify mods of your mod rely on.",
            Required = true,
            AllowMultipleArgumentsPerToken = true
        };
        Option<string[]> tagOption = new("--tag", "-t")
        {
            Description = "To specify mods of your mod rely on.",
            Required = true,
            AllowMultipleArgumentsPerToken = true
        };
        Option<string> titleOption = new("--title", "-t")
        {
            Description = "To set a title of your mod.",
            Required = true
        };
        Option<string> describeOption = new("--describe", "-d")
        {
            Description = "To set a simple describe of your mod.",
            Required = true
        };
        Option<FileInfo> uploadSettingOption = new("--upload-setting", "-u")
        {
            Description = "Using a upload setting file to upload your mod more detail.",
        };
        Option<string> visibilityOption = new("--visibility", "-v")
        {
            Description = "To set visibility of workshop project.",
        };
        Option<string> FriendOnlyOption = new("--FriendOnly")
        {
            Description = "To set visibility of workshop project to FriendOnly.",
        };
        Option<string> PrivateOption = new("--Private")
        {
            Description = "To set visibility of workshop project to Private.",
        };
        Option<string> PublicOption = new("--Public")
        {
            Description = "To set visibility of workshop project to Public.",
        };
        Option<string> ChangeLogOption = new("--ChangeLog", "-C")
        {
            Description = "To set Change Log about update of workshop project.",
        };
        Option<FileInfo> PreviewFileOption = new("--PreviewFile", "-P")
        {
            Description = "To set PreviewFile of workshop project.",
        };

        Option<DirectoryInfo> downloadPathOption = new("--path", "-P")
        {
            Description = "To set the saving path of your mod."
        };
        Option<DirectoryInfo> SteamLibraryOption = new("--steamLibrary", "-L")
        {
            Description = "To specify path of Steam Library about download of you want download",
            Required = true
        };
        Option<ulong> modOption = new("--mod", "-m")
        {
            Description = "To specify the id of a mod in command.",
            Required = true
        };
        Option<bool> infoOption = new("--info", "-i")
        {
            Description = "(probably will build) to set a mark about info mode. IDK what that can using for. "
        };
        Option<bool> EndFlagOption = new("--end-flag", "-e")
        {
            Description = "(probably will build) to set a mark about info mode. IDK what that can using for. "
        };


        rootCommand.Options.Add(SettingOption);
        rootCommand.Options.Add(userOption);
        rootCommand.Options.Add(passwordOption);
        rootCommand.Options.Add(authOption);
        rootCommand.Options.Add(IPCOption);

        Command setCommand = new("set", """
            To set the property values of default setting. 
            Can using option to set base argument, and specify save path of configure file if using --file option.
            The following example mean set the [username] and [password] to file in [saveFile/settingFile]. 

            Example: smb set -u [usename] -p [password] -s [saveFile/settingFile] 
            """);
        Command uploadCommand = new("upload", """
            To upload the selected local project file. 
            """) 
        { pathOption, relyOption, tagOption, titleOption, describeOption, uploadSettingOption,
            visibilityOption, FriendOnlyOption, PrivateOption, PublicOption, ChangeLogOption, modOption };
        uploadCommand.Aliases.Add("update");
        Command downloadCommand = new("download", """
            To download the mod that you specified. (not complete)
            """)
        { appOption, modOption, downloadPathOption };
        Command workshopCommand = new("workshop", """
            To check existing info about you in the worksop you specified. (not complete)
            """) 
        { appOption, modOption, infoOption };

        Action<CommandResult> SettingSourceValidator = result =>
        {
            short time = 0;
            bool SettingFile = (result.GetResult(SettingOption) == null);
            bool UserPass = (result.GetResult(userOption) == null || result.GetResult(passwordOption) == null);
            bool AuthCode = (result.GetResult(authOption) == null);
            if (!SettingFile) time += 1;
            if (!UserPass) time += 1;
            if (!AuthCode) time += 1;

            if (time > 1) result.AddError("Please choose one way of options type to input in [--setting], [--user, --password], [--auth] and [--SDK].");
        };
        uploadCommand.Validators.Add(SettingSourceValidator);
        downloadCommand.Validators.Add(SettingSourceValidator);
        workshopCommand.Validators.Add(SettingSourceValidator);

        // reuse lambda part
        Action<ParseResult> ConfigureSetting = parseResult =>
        {
            if (parseResult.GetValue(userOption) != null && parseResult.GetValue(passwordOption) != null)
            { username = parseResult.GetValue(userOption); password = parseResult.GetValue(passwordOption); }
            if (parseResult.GetValue(authOption) != null)
            { authorityCode = parseResult.GetValue(authOption); }
            if (EnvCheck(parseResult, SettingOption)) ReadSettingFile(settingPath);
        };

        setCommand.SetAction(parseResult =>
        {
            //argument setting
            ConfigureSetting(parseResult);
            SaveSetting();
            return 0;
        });
        uploadCommand.SetAction(parseResult =>
        {
            //login setting
            ConfigureSetting(parseResult);

            uint appID = parseResult.GetValue(appOption);
            DirectoryInfo? uploadPath = parseResult.GetValue(pathOption);
            string? title = parseResult.GetValue(titleOption);
            string? describe = parseResult.GetValue(describeOption);
            ulong[]? relyIDs = parseResult.GetValue(relyOption);
            string[]? tags = parseResult.GetValue(tagOption);
            string? visibility = parseResult.GetValue(visibilityOption);
            string? changeLog = parseResult.GetValue(ChangeLogOption);
            FileInfo? preciveFile = parseResult.GetValue(PreviewFileOption);
            ulong? modID = parseResult.GetValue(modOption);

            try
            {
                UploadMod(
                    appID,
                    uploadPath,
                    title,
                    describe,
                    relyIDs,
                    tags,
                    visibility,
                    changeLog,
                    preciveFile,
                    modID
                    );
            }
            finally
            {
                SteamClient.Shutdown();
            }

        });
        downloadCommand.SetAction(parseResult =>
        {
            //login setting
            ConfigureSetting(parseResult);
            try
            {
                DownloadMod(
                    parseResult.GetValue(appOption),
                    parseResult.GetValue(modOption), 
                    parseResult.GetValue(pathOption),
                    parseResult.GetValue(SteamLibraryOption)
                    );
            }
            finally
            {
                SteamClient.Shutdown();
            }

            return 0;
        });
        workshopCommand.SetAction(parseResult =>
        {
            //login setting
            ConfigureSetting(parseResult);

        });

        rootCommand.Subcommands.Add(setCommand);
        rootCommand.Subcommands.Add(uploadCommand);
        rootCommand.Subcommands.Add(downloadCommand);
        rootCommand.Subcommands.Add(workshopCommand);
        

        ParseResult parseResult = rootCommand.Parse(args);
        Console.WriteLine("insert point");
        return parseResult.Invoke();
    }
    class ProgressBar : IProgress<float>
    {
        float Value = 0;

        public void Report(float value)
        {
            if (Value >= value) return;

            Value = value;

            Console.WriteLine(value);
        }
    }
    static async void UploadMod(uint appID, DirectoryInfo? uploadpath, 
        string? title, string? describe, ulong[]? relyIDs, string[]? tags, 
        string? visibility, string? changeLog, FileInfo? PreviewFile, ulong? UmodID)
    {
        SteamClient.Init(appID);
        Editor mod;
        Item modI;

        if (UmodID != null && UmodID.Value != 0) mod = new Editor(UmodID.Value);
        else mod = Editor.NewCommunityFile.ForAppId(appID);

        if (title != null) mod.WithTitle(title);
        if (describe != null) mod.WithDescription(describe);
        if (uploadpath != null) mod.WithContent(uploadpath.FullName);
        if (tags != null) foreach (var tag in tags) mod.WithTag(tag);
        if (changeLog != null) mod.WithChangeLog(changeLog);
        if (PreviewFile != null) mod.WithPreviewFile(PreviewFile.FullName);
        if (visibility != null) 
            switch (visibility)
            {
                case "FriendsOnly": mod.WithFriendsOnlyVisibility();break;
                case "Private": mod.WithPrivateVisibility(); break;
                case "Public": mod.WithPublicVisibility(); break;
                default: throw new Exception(); 
            }
        //if (false) mod.WithMetaData();
        //if (false) mod.AddKeyValueTag();
        //if (false) mod.RemoveKeyValueTags();
        //if (false) mod.AddAdditionalPreviewFile();
        //if (false) mod.RemoveAdditionalPreviewFile();

        var modR = await mod.SubmitAsync();

        modI = new Item(modR.FileId);
        if (relyIDs != null) foreach (var relyID in relyIDs) await modI.AddDependency(relyID);

        SteamClient.Shutdown();
        return;
    }
    static async Task<string?> CheckModStatus(ulong modID)
    {
        Task getInfo = Item.GetAsync(modID);
        await getInfo.WaitAsync(TimeSpan.FromSeconds(5));
        var itemInfo = await g;
        if (itemInfo?.IsDownloading == true) return"IsDownloading";
        if (itemInfo?.IsInstalled == true) return "IsInstalled";
        return null;
    }
    static async void DownloadMod(uint appID, ulong modID, DirectoryInfo? copypath, DirectoryInfo? librarypath)
    {
        Console.WriteLine("Start");
        SteamClient.Init(appID);

        if (librarypath == null || !Directory.Exists(librarypath.FullName)) librarypath = new DirectoryInfo(@"C:\SteamLibary\");

        string? ReturnDisplay = null;
        try
        {
            ReturnDisplay = CheckModStatus(modID).Result;
        }
        catch (Exception ex) { }

        if (ReturnDisplay == null) {
            if (copypath != null)
            {
                SteamUGC.DownloadAsync(modID);
                MoveModFile(appID, modID, copypath.FullName, librarypath.FullName);
            }
            else SteamUGC.Download(modID);
        
        }
        Console.WriteLine(ReturnDisplay);
        //Console.WriteLine($"Title: {itemInfo?.Title}");
        //Console.WriteLine($"IsInstalled: {itemInfo?.IsInstalled}");
        //Console.WriteLine($"IsDownloading: {itemInfo?.IsDownloading}");
        //Console.WriteLine($"IsDownloadPending: {itemInfo?.IsDownloadPending}");
        //Console.WriteLine($"IsSubscribed: {itemInfo?.IsSubscribed}");
        //Console.WriteLine($"NeedsUpdate: {itemInfo?.NeedsUpdate}");
        //Console.WriteLine($"Description: {itemInfo?.Description}");
        SteamClient.Shutdown();
        //Console.WriteLine("Finish");
    }
    static void CheckWorkshop()
    {

    }

    static bool EnvCheck(ParseResult parseResult, Option<FileInfo> SettingOption)
    {
        FileInfo? extS = parseResult.GetValue(SettingOption);
        if (extS != null) settingPath = extS.FullName;
        return Directory.Exists(settingPath);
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
        config[0] = config[0].Trim();
        if (config[0] == "username") { username = config[1].Trim(); return; }
        if (config[0] == "password") { password = config[1].Trim(); return; }
        if (config[0] == "auth") { authorityCode = config[1].Trim(); return; }
        return;
    }
    static void SaveSetting()
    {
        string[] lines = [];
        if (username != null) lines.Append("username" + '=' + username);
        if (password != null) lines.Append("password" + '=' + password);
        if (authorityCode != null) lines.Append("auth" + '=' + authorityCode);

        File.WriteAllLines(settingPath, lines);
    }
    static async void MoveModFile(uint appID, ulong modID, string movePath, string steamLibrary)
    {
        string Opath = steamLibrary + @"steamapps\workshop\content\" + $"{appID}\\{modID}";

        if (movePath.Last() != '\\') movePath += "\\";
        Directory.Move(Opath, movePath+$"{modID}");
    }
}

