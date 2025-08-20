using System.Collections.Concurrent;

namespace WeatherApi.Services
{
    public class UserRepository : IUserRepositorycs
    {
        private readonly ConcurrentDictionary<string, ApplicationUser> _users = new();

        public Task<ApplicationUser?> GetByEmailAsync(string email)
        {
            _users.TryGetValue(email.ToLower(), out var user);
            return Task.FromResult(user);
        }
    }
}
