using System.Net.Http;
using System.Net.Http.Headers;

namespace MatreshkaVpnApi
{
    public class MatreshkaVpn
    {
        private readonly HttpClient httpClient;
        private readonly string apiUrl = "https://api.matreshkavpn.com/api";
        public MatreshkaVpn()
        {
            httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Safari/537.36");
            httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<string> GetServers()
        {
            var response = await httpClient.GetAsync($"{apiUrl}/v3/server/?ip=192.168.1.1");
            return await response.Content.ReadAsStringAsync();
        }
        
        public async Task<string> GetTariff()
        {
            var response = await httpClient.GetAsync($"{apiUrl}/v1/tariff");
            return await response.Content.ReadAsStringAsync();
        }
    }
}
