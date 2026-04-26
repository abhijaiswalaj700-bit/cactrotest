namespace cactro_api.DTOs
{
    public class CreateReleaseDto
    {
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string? AdditionalInfo { get; set; }
    }
}
