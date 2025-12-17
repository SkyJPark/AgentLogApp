using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentLogApp.Models
{
    [Table("DbInfo")]
    public class DbInfoModel
    {
        [Key,Column("seq")]
        public int Seq { get; set; }
        
        [Column("id"), MaxLength(50)]
        public string Id { get; set; } = string.Empty;

        [Column("name"),  MaxLength(20)]
        public string Name { get; set; } = string.Empty;

        [Column("type"), MaxLength(10)]
        public string? Type { get; set; } = string.Empty;

        [Column("dbName"),  MaxLength(50)]
        public string DbName { get; set; } = string.Empty;
        [Column("Ip"),  MaxLength(20)]
        public string Ip { get; set; } = string.Empty;

        [Column("port"),  MaxLength(10)]
        public string Port { get; set; } = string.Empty;

        [Column("userId"),  MaxLength(20)]
        public string UserId { get; set; } = string.Empty;
        [Column("password"),  MaxLength(100)]
        public string Password { get; set; } = string.Empty;

        [Column("saPassword"), MaxLength(100)]
        public string? SaPassword { get; set; }

        [Column("use")]
        public bool? Use { get; set; }

        [Column("useMemoryLog")]
        public bool? UseMemoryLog { get; set; }

        [Column("useMonthlyClosing")]
        public bool? UseMonthlyClosing { get; set; }

        [Column("monthlyClosingCountry"), MaxLength(100)]
        public string? MonthlyClosingCountry { get; set; }

        [Column("index")]
        public int? Index { get; set; }

        [Column("recordTime")]
        public DateTime RecordTime { get; set; }

        [Column("endTime")]
        public DateTime? EndTime { get; set; }
    }
}
