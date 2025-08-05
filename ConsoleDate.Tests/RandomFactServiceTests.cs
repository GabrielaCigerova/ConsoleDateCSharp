using ConsoleDate.Services;
using ConsoleDate.Models;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using Xunit;

namespace ConsoleDate.Tests
{
    public class RandomFactServiceTests
    {
        [Fact]
        public async Task GetRandomFactTextAsync_ReturnsFactText_WhenResponseIsSuccessful()
        {
            var factJson = JsonSerializer.Serialize(new RandomFact { Text = "This is random fact, wowowow." });

            var handler = new MockHttpMessageHandler(factJson, HttpStatusCode.OK);
            var httpClient = new HttpClient(handler);

            var service = new RandomFactService(httpClient);

            var result = await service.GetRandomFactTextAsync();

            Assert.Equal("This is random fact, wowowow.", result);
        }

        [Fact]
        public async Task GetRandomFactTextAsync_ReturnsNull_WhenResponseFails()
        {
            var handler = new MockHttpMessageHandler("Internal Server Error", HttpStatusCode.InternalServerError);
            var httpClient = new HttpClient(handler);

            var service = new RandomFactService(httpClient);

            var result = await service.GetRandomFactTextAsync();
            Assert.Null(result);
        }
    }
}
