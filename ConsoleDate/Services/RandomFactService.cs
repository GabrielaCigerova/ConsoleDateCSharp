using ConsoleDate.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsoleDate.Services
{
    public class RandomFactService
    {
        private readonly HttpClient _httpClient;

        public RandomFactService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string?> GetRandomFactTextAsync()
        {
            try
            {
                string url = "https://uselessfacts.jsph.pl/api/v2/facts/random?language=en";
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                var fact = JsonSerializer.Deserialize<RandomFact>(json);
                return fact?.Text;
            }
            catch
            {
                return null;
            }
        }
    }
}
