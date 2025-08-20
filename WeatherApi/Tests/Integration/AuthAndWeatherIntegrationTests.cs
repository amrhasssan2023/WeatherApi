using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using WeatherApi.Dtos;
using Xunit;

namespace WeatherApi.Tests.Integration
{
    public class AuthAndWeatherIntegrationTests: IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public AuthAndWeatherIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task CanRegister_Login_And_GetWeather()
        {
            var client = _factory.CreateClient();

            // Register
            var register = new RegisterModel {  Email = "testuser", Password = "P@ssw0rd" };
            var regResp = await client.PostAsJsonAsync("/api/auth/register", register);
            regResp.EnsureSuccessStatusCode();

            // Login
            var login = new LogInModel { Email = "testuser", Password = "P@ssw0rd" };
            var loginResp = await client.PostAsJsonAsync("/api/auth/login", login);
            loginResp.EnsureSuccessStatusCode();

            var loginObj = await loginResp.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            Assert.NotNull(loginObj);
            Assert.True(loginObj!.ContainsKey("token"));

            var token = loginObj["token"];
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Get weather
            var weatherResp = await client.GetAsync("/api/weather?city=Alexandria");
            weatherResp.EnsureSuccessStatusCode();

            var weather = await weatherResp.Content.ReadFromJsonAsync<WeatherResponse>();
            Assert.Equal("Alexandria", weather!.City);
            Assert.False(string.IsNullOrEmpty(weather.Condition));
        }
    }
}

