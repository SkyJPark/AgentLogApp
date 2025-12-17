using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentLogApp.Models
{
    [Table("DbAgentInfo")]
    public class DbAgentInfoModel
    {
        [Key, Column("seq")]
        public int Seq { get; set; }

        [Column("id"), MaxLength(50)]
        public string Id { get; set; } = string.Empty;

        [Column("name"), MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Column("description"), MaxLength(1000)]
        public string? Description { get; set; }

        [Column("use")]
        public bool? Use { get; set; }

        [Column("recordTime")]
        public DateTime RecordTime { get; set; }

        [Column("endTime")]
        public DateTime? EndTime { get; set; }
    }
}
