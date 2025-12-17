using AgentLogApp.Models;

namespace AgentLogApp.Utils
{
    public class HttpUtil
    {
        private static readonly HttpClient client = new HttpClient();
        public HttpUtil()
        {
            HttpClientHandler clientHandler = new HttpClientHandler();
            clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };
        }

        // 한국 수출딥은행 API
        // https://www.koreaexim.go.kr/ir/HPHKIR020M01?apino=2&viewtype=C&searchselect=&searchword=
        public static class ExchageUtil
        {
            private static readonly string authKey = "WGUubYIihCXWMzWnfTwcBT8dO56aI5hS";

            public static async Task<List<ExchangeRateResponseModel>?> GetExchangeRate()
                => await client.GetFromJsonAsync<List<ExchangeRateResponseModel>>($"https://oapi.koreaexim.go.kr/site/program/financial/exchangeJSON?authkey={authKey}&searchdate={DateTime.Now.ToString("yyyyMMdd")}&data=AP01");                
            
        }
    }
}
