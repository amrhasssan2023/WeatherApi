using System.ComponentModel.DataAnnotations;

namespace WeatherApi.Dtos
{
    public class RegisterModel : Request
    {
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        [MaxLength(256)]
        public string UserName { get; set; } = string.Empty;

    }
}
