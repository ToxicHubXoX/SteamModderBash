using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


namespace SteamSDK
{

    namespace SDK
    {

        public enum ESteamAPIInitResult
        {
            k_ESteamAPIInitResult_OK = 0,
            k_ESteamAPIInitResult_FailedGeneric = 1, // Some other failure
            k_ESteamAPIInitResult_NoSteamClient = 2, // We cannot connect to Steam, steam probably isn't running
            k_ESteamAPIInitResult_VersionMismatch = 3, // Steam client appears to be out of date
        };
        public class steam_api
        {
            [DllImport("sdkencryptedappticket64")]
            public static extern bool SteamAPI_Init();
            [DllImport("sdkencryptedappticket64")]
            public static extern void SteamAPI_ReleaseCurrentThreadMemory();
            [DllImport("sdkencryptedappticket64")]
            public static extern bool SteamAPI_RestartAppIfNecessary(UInt32 unOwnAppID);
            [DllImport("sdkencryptedappticket64")]
            public static extern void SteamAPI_RunCallbacks();
            [DllImport("sdkencryptedappticket64")]
            public static extern void SteamAPI_SetMiniDumpComment(string pchMsg);
            [DllImport("sdkencryptedappticket64")]
            public static extern void SteamAPI_Shutdown();
            [DllImport("sdkencryptedappticket64")]
            public unsafe static extern void SteamAPI_WriteMiniDump(UInt32 uStructuredExceptionCode, void* pvExceptionInfo, UInt32 uBuildID);
        }
        namespace ISteam
        {
            public class HTTP
            {

            }
            public class User
            {

            }

            public class UGC
            {

            }
        }
    }
}
