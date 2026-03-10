

namespace FinTrack.Services
{
    public static class NetworkHelper
    {
        public static async  Task<bool> IsInternetAvailable(int timeoutSeconds=3)
        {
            try
            {
                var client = App.HttpClient;

                client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);

                var response = await client.GetAsync("health");

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
