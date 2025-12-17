using AgentLogApp.Data;
using AgentLogApp.Models;
using AgentLogApp.Utils;
using Serilog;
using System.Data;

namespace AgentLogApp.Services
{
    public class DbMemoryHistoryService : IHostedService, IDisposable
    {
        private Timer? timer = null;
        private readonly IServiceProvider serviceProvider;
        public DbMemoryHistoryService(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public Task StartAsync(CancellationToken stoppingToken)
        {
            timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(10));
            return Task.CompletedTask;
        }

        private void DoWork(object? state)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                using var db = scope.ServiceProvider.GetService<AppDbContext>()!;

                var dbInfos = db.DbInfos.Where(x => x.UseMemoryLog ?? false && !string.IsNullOrWhiteSpace(x.SaPassword))
                    .GroupBy(x => x.Seq).Select(x => new
                    {
                        seq = x.Key,
                        dbName = x.Max(y => y.DbName),
                        ip = x.Max(y => y.Ip),
                        port = x.Max(y => y.Port),
                        userId = x.Max(y => y.UserId),
                        password = x.Max(y => y.SaPassword)
                    }).ToList();
                if (dbInfos == null || dbInfos.Count == 0)
                    return;

                foreach (var dbInfo in dbInfos)
                {
                    try
                    {
                        var remoteConnectionString = DbUtil.GetConnectionString("master", dbInfo.ip!, dbInfo.port!, "sa", dbInfo.password!);

                        var dataRow0 = DbUtil.GetDataRow(@"select  (total_physical_memory_kb/1024) as Total_OS_Memory_MB,
        (available_physical_memory_kb/1024) as Available_OS_Memory_MB
from    sys.dm_os_sys_memory;", remoteConnectionString);

                        var dataRow1 = DbUtil.GetDataRow(@"select  (physical_memory_in_use_kb/1024) as Memory_used_by_Sqlserver_MB,
        (locked_page_allocations_kb/1024) as Locked_pages_used_by_Sqlserver_MB,
        (total_virtual_address_space_kb/1024) as Total_VAS_in_MB,
        process_physical_memory_low,  
        process_virtual_memory_low  
from    sys.dm_os_process_memory;", remoteConnectionString);

                        var dataRow2 = DbUtil.GetDataRow(@"
select  sqlserver_start_time,
        (committed_kb/1024) as Total_Server_Memory_MB,
        (committed_target_kb/1024)  as Target_Server_Memory_MB
from    sys.dm_os_sys_info;", remoteConnectionString);

                        if(dataRow2 == null)
                            dataRow2 = DbUtil.GetDataRow(@"
select  sqlserver_start_time,
        null as Total_Server_Memory_MB,
        null as Target_Server_Memory_MB
from    sys.dm_os_sys_info;", remoteConnectionString);

                        if (dataRow0 == null && dataRow1 == null && dataRow2 == null)
                            continue;                       

                        var dbHistory = new DbMemoryHistoryModel
                        {
                            DbSeq = dbInfo.seq,
                            DateTime = DateTime.Now
                        };
                        if (dataRow0 != null)
                        {
                            dbHistory.TotalOSMemory = Convert.ToInt32(dataRow0["Total_OS_Memory_MB"]);
                            dbHistory.AvailableOSMemory = Convert.ToInt32(dataRow0["Available_OS_Memory_MB"]);
                        }
                        if (dataRow1 != null)
                        {
                            dbHistory.MemoryUsedBySqlserver = Convert.ToInt32(dataRow1["Memory_used_by_Sqlserver_MB"]);
                            dbHistory.LockedPagesUsedBySqlserver = Convert.ToInt32(dataRow1["Locked_pages_used_by_Sqlserver_MB"]);
                            dbHistory.TotalVASIn = Convert.ToInt32(dataRow1["Total_VAS_in_MB"]);
                            dbHistory.ProcessPhysicalMemory = Convert.ToInt32(dataRow1["process_physical_memory_low"]);
                            dbHistory.ProcessVirtualMemory = Convert.ToInt32(dataRow1["process_virtual_memory_low"]);
                        }
                        if (dataRow2 != null)
                        {
                            if (dataRow2["Total_Server_Memory_MB"] != DBNull.Value)
                                dbHistory.TotalServerMemory = Convert.ToInt32(dataRow2["Total_Server_Memory_MB"]);
                            if (dataRow2["Target_Server_Memory_MB"] != DBNull.Value)
                                dbHistory.TargetServerMemory = Convert.ToInt32(dataRow2["Target_Server_Memory_MB"]);
                            dbHistory.SqlserverStartTime = Convert.ToDateTime(dataRow2["sqlserver_start_time"]);
                        }

                        db.DbMemoryHistories.Add(dbHistory);

                        var dbMemory = db.DbMemories.FirstOrDefault(x => x.DbSeq == dbHistory.DbSeq);
                        if (dbMemory != null)
                        {
                            dbMemory.TotalOSMemory = dbHistory.TotalOSMemory;
                            dbMemory.AvailableOSMemory = dbHistory.AvailableOSMemory;
                            dbMemory.MemoryUsedBySqlserver = dbHistory.MemoryUsedBySqlserver;
                            dbMemory.LockedPagesUsedBySqlserver = dbHistory.LockedPagesUsedBySqlserver;
                            dbMemory.TotalVASIn = dbHistory.TotalVASIn;
                            dbMemory.ProcessPhysicalMemory = dbHistory.ProcessPhysicalMemory;
                            dbMemory.ProcessVirtualMemory = dbHistory.ProcessVirtualMemory;
                            dbMemory.TotalServerMemory = dbHistory.TotalServerMemory;
                            dbMemory.TargetServerMemory = dbHistory.TargetServerMemory;
                            dbMemory.SqlserverStartTime = dbHistory.SqlserverStartTime;
                            dbMemory.DateTime = DateTime.Now;
                        }

                        else
                        {
                            db.DbMemories.Add(new DbMemoryModel
                            {
                                DbSeq = dbHistory.DbSeq,
                                TotalOSMemory = dbHistory.TotalOSMemory,
                                AvailableOSMemory = dbHistory.AvailableOSMemory,
                                MemoryUsedBySqlserver = dbHistory.MemoryUsedBySqlserver,
                                LockedPagesUsedBySqlserver = dbHistory.LockedPagesUsedBySqlserver,
                                TotalVASIn = dbHistory.TotalVASIn,
                                ProcessPhysicalMemory = dbHistory.ProcessPhysicalMemory,
                                ProcessVirtualMemory = dbHistory.ProcessVirtualMemory,
                                TotalServerMemory = dbHistory.TotalServerMemory,
                                TargetServerMemory = dbHistory.TargetServerMemory,
                                SqlserverStartTime = dbHistory.SqlserverStartTime,
                                DateTime = DateTime.Now
                            });
                        }
                        db.SaveChanges();


                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }
        }
        public Task StopAsync(CancellationToken stoppingToken)
        {
            timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose() => timer?.Dispose();
    }
}