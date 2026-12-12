namespace ThesisManagementSystem.Application.Dtos
{
    public class SupervisorCapacityDto
    {
        public Guid SupervisorId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int MaxGroups { get; set; }
        public int CurrentGroupCount { get; set; }
        public int AvailableSlots { get; set; }
        public bool HasCapacity { get; set; }
    }
}