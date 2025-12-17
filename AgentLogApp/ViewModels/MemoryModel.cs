namespace AgentLogApp.ViewModels
{
    public class MemoryModel
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string Ip { get; set; } = string.Empty;
        public int? TotalOSMemory { get; set; }        
        public int? AvailableOSMemory { get; set; }
        public int? MemoryUsedBySqlserver { get; set; }
        public double? MemoryUsage { get; set; }
        public DateTime? SqlserverStartTime { get; set; }
        public DateTime DateTime { get; set; }
    }
}
