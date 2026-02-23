using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrackLibrary.Services
{
    public static class NetworkHelper
    {
        public static bool IsInternetAvailable(int timeoutSeconds=3)
        {
            try
            {
                using var client = new HttpClient();
                client.Timeout=TimeSpan.FromSeconds(timeoutSeconds);
                var response = client.GetAsync("http://localhost:5223/health").Result;
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
