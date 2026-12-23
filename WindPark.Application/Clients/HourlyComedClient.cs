using System.Net;
using System.Net.Http.Json;
using WindPark.Models.DTO;

namespace WindPark.Clients
{
    public class HourlyComedClient
    {
        private readonly HttpClient _httpClient;
        private const string _apiUrl = "https://hourlypricing.comed.com/api";

        public HourlyComedClient()
        {
            HttpClientHandler handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.All
            };

            _httpClient = new HttpClient(handler);
        }

        public async Task<List<HourlyComed5MinuteFeed>?> GetHourlyComed5MinuteFeedInDateRange(DateTime startDate, DateTime endDate)
        {
            if(startDate.Date > DateTime.Now.Date || endDate.Date > DateTime.Now.Date ||
                startDate.Date < DateTime.Now.AddDays(-7).Date || endDate.Date < DateTime.Now.AddDays(-7).Date ||
                endDate.Date < startDate.Date)
            {
                throw new ArgumentException("This date is not valid.");
            }

            startDate = startDate.Date.AddDays(-1);

            DateTime startDateWithoutTime = new DateTime(startDate.Year, startDate.Month, startDate.Day, 18, 0, 0, DateTimeKind.Utc);
            DateTime endDateWithoutTime = new DateTime(endDate.Year, endDate.Month, endDate.Day, 23, 59, 59, DateTimeKind.Utc);

            return await _httpClient.GetFromJsonAsync<List<HourlyComed5MinuteFeed>>
                ($"{_apiUrl}?type=5minutefeed&datestart={startDateWithoutTime.ToString("yyyyMMddHHmm")}" +
                $"&dateend={endDateWithoutTime.ToString("yyyyMMddHHmm")}");
        }
    }
}
