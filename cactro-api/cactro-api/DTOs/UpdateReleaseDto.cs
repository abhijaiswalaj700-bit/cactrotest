namespace cactro_api.DTOs
{
    public class UpdateReleaseDto
    {
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string? AdditionalInfo { get; set; }
        public List<UpdateStepDto> Steps { get; set; } = new();
    }
}
