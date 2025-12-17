using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentLogApp.Models
{
    [Table("AgentJobHistory")]
    public class AgentJobHistoryModel
    {        
        [Key, Column("id")]
        public int Id { get; set; }

        [Column("agent_seq")]
        public int AgentSeq { get; set; }

        [Column("run_date")]
        public int RunDate { get; set; }

        [Column("run_time")]
        public int RunTime { get; set; }

        [Column("instance_id")]
        public int InstanceId { get; set; }

        [Column("step_id")]
        public int StepId { get; set; }

        [Column("server"), MaxLength(128)]
        public string Server { get; set; } = string.Empty;

        [Column("name"), MaxLength(128)]
        public string Name { get; set; } = string.Empty;

        [Column("step_name"), MaxLength(128)]
        public string StepName { get; set; } = string.Empty;

        [Column("message"), MaxLength(128)]
        public string? Message { get; set; }

        [Column("run_duration")]
        public int RunDuration { get; set; }

        [Column("run_status")]
        public int RunStatus { get; set; }

        [Column("retries_attempted")]
        public int RetriesAttempted { get; set; }
        [Column("datetime")]
        public DateTime Datetime { get; set; }
    }
}
