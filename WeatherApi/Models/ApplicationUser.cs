namespace WeatherApi.Models
{
    public class ApplicationUser : Request
    {
        public Guid Id { get; set; }
        [MaxLength(100)]
        public string FristName { get; set; } = string.Empty;
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        [MaxLength(250)]
        public string UserName { get; set; } = string.Empty;

    }
}
