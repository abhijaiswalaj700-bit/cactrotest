namespace cactro_api.DTOs
{
    public class ReleaseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string? AdditionalInfo { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<StepDto> Steps { get; set; } = new();
    }
}
