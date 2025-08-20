using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using WeatherApi.Services;
using Xunit;
namespace WeatherApi.Tests.Unit
{
    public class WeatherServiceTests
    {
        [Fact]
        public async Task GetWeatherAsync_Returns_CachedResult_OnSecondCall()
        {
            var memory = new MemoryCache(new MemoryCacheOptions());
            var service = new WeatherService(memory, new NullLogger<WeatherService>());

            var city = "Cairo";
            var first = await service.GetWeatherAsync(city);
            var second = await service.GetWeatherAsync(city);

            Assert.Equal(first.City, second.City);
            Assert.Equal(first.Condition, second.Condition);
            Assert.Equal(first.TemperatureC, second.TemperatureC);
            Assert.Equal(first.RetrievedAt, second.RetrievedAt);
        }
    }
}
