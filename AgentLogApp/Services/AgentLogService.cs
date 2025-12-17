using AgentLogApp.Data;
using AgentLogApp.Models;
using AgentLogApp.Utils;
using Serilog;
using System.Data;


namespace AgentLogApp.Services
{    public class AgentLogService : IHostedService, IDisposable
    {
        private Timer? timer = null; private readonly IServiceProvider serviceProvider;
        public AgentLogService(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public Task StartAsync(CancellationToken stoppingToken)
        {            
            timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(20));
            return Task.CompletedTask;
        }

        private void DoWork(object? state)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                using var db = scope.ServiceProvider.GetService<AppDbContext>()!;

                var agents = db.DbAgentInfos.Join(db.DbInfos, agent => agent.Id, db => db.Id, (agent, db) => new { Agent = agent, Db = db })
                    .Where(x => x.Agent.Use ?? false)
                    .Select(x => new
                    {
                        x.Agent.Seq,
                        x.Agent.Id,
                        x.Agent.Name,
                        x.Db.DbName,
                        x.Db.Ip,
                        x.Db.Port,
                        x.Db.UserId,
                        x.Db.Password,
                        x.Db.SaPassword
                    }).ToList();


                if (agents == null || agents.Count == 0)
                    return;                

                foreach (var agent in agents)
                {
                    try
                    {
                        var remoteConnectionString = DbUtil.GetConnectionString("master", agent.Ip, agent.Port, "sa", agent.SaPassword!);                           

                        //기존에 로그가 있으면 받은 로그 이후부터 요청, 로그가 없으면 3일치
                        var maxId = -1;
                        var jobIds = db.AgentJobHistories.Where(x => x.AgentSeq == agent.Seq);
                        if (jobIds.Any())
                            maxId = jobIds.Max(x => x.InstanceId);                       
                        var whereString = maxId >= 0 ?
                            "a.instance_id >= " + maxId : " a.run_date >= " + DateTime.Now.AddDays(-3).ToString("yyyyMMdd");

                        //해당서버 agent log 가져옴  run_status =0 오류   1  정상
                        var dataTableLog = DbUtil.GetDataTable(@$"select run_date, run_time, instance_id, step_id, [server], name, step_name, [message], run_duration, retries_attempted, run_status
from  msdb.dbo.sysjobhistory a inner join msdb.dbo.sysjobs b on a.job_id = b.job_id
where b.name = '{agent.Name}' and {whereString} order by run_date desc , run_time desc", remoteConnectionString);

                        if (dataTableLog == null)
                            continue;

                        foreach (DataRow row in dataTableLog.Rows)
                        {
                            var job = db.AgentJobHistories.FirstOrDefault(x => x.AgentSeq == agent.Seq && x.InstanceId == Convert.ToInt32(row["instance_id"]));
                            if (job == null)
                            {
                                db.AgentJobHistories.Add(new AgentJobHistoryModel
                                {
                                    AgentSeq = agent.Seq,
                                    InstanceId = Convert.ToInt32(row["instance_id"]),
                                    RunDate = Convert.ToInt32(row["run_date"]),
                                    RunTime = Convert.ToInt32(row["run_time"]),
                                    StepId = Convert.ToInt32(row["step_id"]),
                                    Server = row["server"].ToString()!,
                                    Name = row["name"].ToString()!,
                                    StepName = row["step_name"].ToString()!,
                                    Message = row["message"].ToString(),
                                    RunDuration = Convert.ToInt32(row["run_duration"]),
                                    RunStatus = Convert.ToInt32(row["run_status"]),
                                    RetriesAttempted = Convert.ToInt32(row["retries_attempted"]),
                                    Datetime = DateTime.Now
                                });                               
                            }
                            else
                            {
                                job.RunDate = Convert.ToInt32(row["run_date"]);
                                job.RunTime = Convert.ToInt32(row["run_time"]);
                                job.StepId = Convert.ToInt32(row["step_id"]);
                                job.Server = row["server"].ToString()!;
                                job.Name = row["name"].ToString()!;
                                job.StepName = row["step_name"].ToString()!;
                                job.Message = row["message"].ToString();
                                job.RunDuration = Convert.ToInt32(row["run_duration"]);
                                job.RunStatus = Convert.ToInt32(row["run_status"]);
                                job.RetriesAttempted = Convert.ToInt32(row["retries_attempted"]);
                                job.Datetime = DateTime.Now;


                            }
                            db.SaveChanges();
                        }
                    }
                    catch(Exception ex)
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
