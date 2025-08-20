namespace WeatherApi.Services
{
    public interface IAuthService
    {
        Task<AuthModel> RegisterAsync(RegisterModel model);
        Task<AuthModel> LogInAsync(LogInModel model);
    }
}
