namespace FinTrack.Services.Infrastructure
{
    public static class NetworkHelper
    {
        public static async  Task<bool> IsInternetAvailable(int timeoutSeconds=3)
        {
            try
            {
                var client = App.HttpClient;

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));

                var response = await client.GetAsync("health", cts.Token);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
