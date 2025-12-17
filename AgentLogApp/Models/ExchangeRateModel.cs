using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentLogApp.Models
{
    [Table("ExchangeRate")]
    public class ExchangeRateModel
    {
        [Key]
        public int Id { get; set; }                
        public string Country { get; set; } = string.Empty;
        public Single ExchangeRate { get; set; }
        public DateTime DateTime { get; set; }
    }
}
