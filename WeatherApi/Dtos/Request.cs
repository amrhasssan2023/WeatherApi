using System.ComponentModel.DataAnnotations;

namespace WeatherApi.Dtos
{
    public class Request
    {
        [MaxLength(128)]
        public string Email { get; set; } = string.Empty;
        [MaxLength(256)]
        public string Password { get; set; } = string.Empty;
    }
}
