namespace cactro_api.Entities
{
    public class Release
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string? AdditionalInfo { get; set; }
        public List<ReleaseStep> Steps { get; set; } = new();
    }
}
