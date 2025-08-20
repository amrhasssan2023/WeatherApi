namespace WeatherApi.Services
{
    public interface IUserRepositorycs
    {
        Task<ApplicationUser?> GetByEmailAsync(string email);
    }
}
