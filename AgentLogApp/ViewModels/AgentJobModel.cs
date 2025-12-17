namespace AgentLogApp.ViewModels
{
    public class AgentJobModel
    {
        public int Id { get; set; }

        public string CompanyName { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
        
        public DateTime RunDateTime { get; set; }        

        public int InstanceId { get; set; }

        public int StepId { get; set; }         

        public string StepName { get; set; } = string.Empty;

        public string? Message { get; set; }

        public string RunDuration { get; set; } = string.Empty;

        public int RunStatus { get; set; }
    }
}
