namespace cactro_api.Entities
{
    public class ReleaseStep
    {
        public int Id { get; set; }
        public int ReleaseId { get; set; }
        public Release Release { get; set; } = null!;
        public int StepIndex { get; set; }
        public bool IsCompleted { get; set; }
    }
}
