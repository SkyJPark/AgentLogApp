using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentLogApp.Models
{
    [Table("DbMemoryHistory")]
    public class DbMemoryHistoryModel
    {
        [Key]
        public int Id { get; set; }        
        public int DbSeq { get; set; }
        public int? TotalOSMemory { get; set; }
        public int? AvailableOSMemory { get; set; }
        public int? MemoryUsedBySqlserver { get; set; }
        public int? LockedPagesUsedBySqlserver { get; set; }
        public int? TotalVASIn { get; set; }
        public int? ProcessPhysicalMemory { get; set; }
        public int? ProcessVirtualMemory { get; set; }
        public int? TotalServerMemory { get; set; }
        public int? TargetServerMemory { get; set; }
        public DateTime? SqlserverStartTime { get; set; }
        public DateTime DateTime { get; set; }
    }
}