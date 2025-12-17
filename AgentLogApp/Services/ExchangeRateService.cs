using AgentLogApp.Data;
using AgentLogApp.Models;
using AgentLogApp.Utils;

namespace AgentLogApp.Services
{
    public class ExchangeRateService : IHostedService, IDisposable
    {
        private Timer? timer = null; 
        private readonly IServiceProvider serviceProvider;
        private readonly ILogger logger;
        public ExchangeRateService(IServiceProvider serviceProvider, ILogger<ExchangeRateService> logger)
        {
            this.serviceProvider = serviceProvider;
            this.logger = logger;
        }

        public Task StartAsync(CancellationToken stoppingToken)
        {
            logger.LogTrace("ExchangeRateService is starting.");
            logger.LogWarning("ExchangeRateService is starting.");
            logger.LogInformation("ExchangeRateService is starting.");
            timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(10));
            return Task.CompletedTask;
        }

        private void DoWork(object? state)
        {
            using var scope = serviceProvider.CreateScope();
            using var db = scope.ServiceProvider.GetService<AppDbContext>()!;
            using var transaction = db.Database.BeginTransaction();
            try
            {
                var exchageRates = HttpUtil.ExchageUtil.GetExchangeRate().Result;
                if (exchageRates == null || exchageRates.Count == 0)
                    return;                
                
                exchageRates.Where(x=> x.CUR_UNIT.Contains("USD") || x.CUR_UNIT.Contains("JPY") || x.CUR_UNIT.Contains("CNH")).ToList().ForEach(x =>
                {
                    var counttryCode = x.CUR_UNIT.Replace("(100)", string.Empty);
                    var exchangeRate = db.Exchanges.FirstOrDefault(y => y.Country == counttryCode);
                    var exchange = Convert.ToSingle(x.DEAL_BAS_R.ToString().Replace(",", ""));
                    if (exchangeRate == null)
                    {
                        db.Exchanges.Add(new ExchangeRateModel
                        {
                            Country = counttryCode,
                            ExchangeRate = exchange,
                            DateTime = DateTime.Now
                        });
                    }
                    else
                    {
                        exchangeRate.ExchangeRate = exchange;
                        exchangeRate.DateTime = DateTime.Now;
                    }
                });
                db.SaveChanges();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);                
                transaction.Rollback();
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
