namespace AgentLogApp.ViewModels
{
    public class MonthlyClosingModel
    {
        public string Name { get; set; } = string.Empty;
        public string? Type { get; set; }
        public int? TotalMember { get; set; }
        public int? TotalRegisteredMember { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? TotalFunction { get; set; }
    }
}
