using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentLogApp.Models
{
    [Table("HealthCheck")]
    public class HealthCheckModel
    {
        [Key]
        public int Id { get; set; }
        public string Program { get; set; } = string.Empty;
        public bool? Use { get; set; }
        public DateTime DateTime { get; set; }

    }
}
