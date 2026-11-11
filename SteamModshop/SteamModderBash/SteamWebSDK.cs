using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace SteamSDK.WebSDK
{
    public class WebBase
    {
        public required HttpClient client = new HttpClient();
        public Uri WebApiBaseAddress = new Uri("https://partner.steam-api.com/");

        public void Clear()
        {
            client;
        }
    }
    public class IPlayerService
    {

    }
}
