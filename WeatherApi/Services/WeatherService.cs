using System.Diagnostics;

namespace WeatherApi.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<WeatherResponse> _logger;
        private readonly string CacheKey = "WeatherCacheKey";
        private MemoryCache memory;
        private NullLogger<WeatherService> nullLogger;
        public WeatherService(IMemoryCache cache, ILogger<WeatherResponse> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public WeatherService(MemoryCache memory, NullLogger<WeatherService> nullLogger)
        {
            this.memory = memory;
            this.nullLogger = nullLogger;
        }
        public Task<WeatherResponse> GetWeatherAsync(string city)
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            if (_cache.TryGetValue(CacheKey, out WeakReference weather))
            {
                _logger.Log(LogLevel.Information, "The Weather City Found");

            }
            else
            {
                _logger.Log(LogLevel.Information, "The Weather City not Found");

                var CacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromSeconds(45))
                    .SetAbsoluteExpiration(TimeSpan.FromSeconds(3600))
                    .SetPriority(CacheItemPriority.Normal);

                _cache.Set(CacheKey, weather, CacheEntryOptions);
            }

            var seed = city.ToLowerInvariant().Aggregate(0, (a, c) => a + c);
            var tempC = 10 + (seed % 20) + (seed % 5) * 0.1;
            var condition = (seed % 3) switch
            {
                0 => "Sunny",
                1 => "Cloudy",
                _ => "Rain"
            };

            var response = new WeatherResponse
            {
                City = city,
                RetrievedAt = DateTime.UtcNow,
                Condition = condition,
                TemperatureC = Math.Round(tempC, 1)

            };

            stopWatch.Stop();
            _logger.Log(LogLevel.Information, "Passed Time" + stopWatch.ElapsedMilliseconds);

            return Task.FromResult(response);
        }
    }
}
