using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenMeteo;
using WindPark.Clients;
using WindPark.Database;
using WindPark.Extensions;
using WindPark.Models;
using WindPark.Models.DTO;

namespace WindPark.Services
{
    public class WindTurbineService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public WindTurbineService(ApplicationDbContext context, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        ///     This method returns value of power for wind turbine.
        /// </summary>
        public async Task<double> CurrentPower(CalculateCurrentPower calculate)
        {
            var currentTurbine = await _context.WindTurbines.SingleOrDefaultAsync(wt => wt.Id == calculate.WindTurbineId);

            var windSpeedSettings = await _context.WindSpeedSettings.SingleAsync();

            if (currentTurbine == null)
            {
                throw new ArgumentException("This wind turbine does not exist.");
            }

            return PowerFormula(calculate.CurrentSpeed, windSpeedSettings, currentTurbine);
        }

        /// <summary>
        ///     This method enables add wind turbine by user.
        /// </summary>
        public async Task<WindTurbine> AddWindTurbine(WindTurbineAdd windTurbineAdd, string userId)
        {
            if(windTurbineAdd.InstalledPower <= 0)
            {
                throw new ArgumentException("Installed power must be a positive value.");
            }

            var userExists = await _userManager.FindByIdAsync(userId);

            if (userExists == null)
            {
                throw new ArgumentException("This user does not exist.");
            }

            var result = await _context.WindTurbines.AddAsync(new WindTurbine
            {
                InstalledPower = windTurbineAdd.InstalledPower,
                PositionX = windTurbineAdd.PositionX,
                PositionY = windTurbineAdd.PositionY,
                UserId = userId
            });

            await _context.SaveChangesAsync();

            return result.Entity;
        }

        /// <summary>
        ///     This method returns all wind turbines.
        /// </summary>
        public async Task<List<WindTurbine>> AllWindTurbines()
        {
            return await _context.WindTurbines.ToListAsync();
        }

        /// <summary>
        ///     This method returns all wind turbine by user from context.
        /// </summary>
        public async Task<List<WindTurbine>> AllWindTurbinesByUserId()
        {
            var currentUserId = _httpContextAccessor.HttpContext?.GetUserId();

            var windTurbine = _context.WindTurbines.Where(windTurbine => windTurbine.UserId == currentUserId);

            return await windTurbine.ToListAsync();
        }

        /// <summary>
        ///     This method calculates wind turbine power based on current wind speed.
        /// </summary>
        private double PowerFormula(double currentSpeed, WindSpeedSettings windSpeedSettings, WindTurbine currentTurbine)
        {
            if (currentSpeed < windSpeedSettings.Min)
            {
                return 0;
            }
            else if (currentSpeed >= windSpeedSettings.Min && currentSpeed < windSpeedSettings.Full)
            {
                return (currentSpeed - windSpeedSettings.Min) /
                    (windSpeedSettings.Max - windSpeedSettings.Min) *
                    currentTurbine.InstalledPower;
            }
            else if (currentSpeed < windSpeedSettings.Max && currentSpeed >= windSpeedSettings.Full)
            {
                return currentTurbine.InstalledPower;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        ///     This method returns daily power and speed report for wind turbine.
        /// </summary>
        public async Task<List<DailyWindTurbineReport>> DailyPowerAndSpeedReport(string turbineId)
        {
            var currentUserId = _httpContextAccessor.HttpContext?.GetUserId();
            if(currentUserId == null)
            {
                throw new ArgumentException("User id does not exist.");
            }

            var windTurbine = await _context.WindTurbines.SingleOrDefaultAsync(turbine => turbine.Id == turbineId);
            if(windTurbine == null)
            {
                throw new ArgumentException("This turbine does not exist.");
            }

            var isAdmin = _httpContextAccessor.HttpContext?.User.IsInRole(Constants.RoleAdmin) ?? false;
            if(!isAdmin && windTurbine.UserId != currentUserId)
            {
                throw new ArgumentException("This turbine is not from this user.");
            }

            OpenMeteoClient openMeteoClient = new OpenMeteoClient();

            var dailyWeatherForecast = await openMeteoClient.QueryAsync(new WeatherForecastOptions
            {
                Latitude = (float)windTurbine.PositionX,
                Longitude = (float)windTurbine.PositionY,
                Hourly = new HourlyOptions(HourlyOptionsParameter.windspeed_120m),
                Windspeed_Unit = WindspeedUnitType.ms,
                Past_Days = 7
            });

            List<DailyWindTurbineReport> dailyPowerAndSpeedList = new List<DailyWindTurbineReport>();

            var windSpeedSettings = await _context.WindSpeedSettings.SingleAsync();

            for (int i = 0; i < dailyWeatherForecast.Hourly.Time.Length; i+=24)
            {
                var currentWindSpeed = dailyWeatherForecast.Hourly.Windspeed_120m.ToList().GetRange(i, 24);

                dailyPowerAndSpeedList.Add(new DailyWindTurbineReport
                {
                    Date = DateTime.Parse(dailyWeatherForecast.Hourly.Time[i]),
                    WindSpeed = currentWindSpeed,
                    WindTurbinePower = currentWindSpeed.Select(windSpeed =>
                                        (float?)PowerFormula((double)windSpeed, windSpeedSettings, windTurbine)).ToList()
                });
            }

            return dailyPowerAndSpeedList;
        }

        /// <summary>
        ///     This method returns power and speed report for wind turbine.
        /// </summary>
        public async Task<WindTurbineReport> PowerAndSpeedReport(string turbineId)
        {
            var dailyReport = await DailyPowerAndSpeedReport(turbineId);

            var windTurbine = await _context.WindTurbines.SingleOrDefaultAsync(turbine => turbine.Id == turbineId);

            var windSpeedSettings = await _context.WindSpeedSettings.SingleAsync();

            WindTurbineReport powerAndSpeed = new WindTurbineReport
            {
                DailyWindTurbineReportList = dailyReport,
                MinSpeed = windSpeedSettings.Min,
                FullSpeed = windSpeedSettings.Full,
                MaxSpeed = windSpeedSettings.Max,
                InstalledPower = windTurbine.InstalledPower
            };

            return powerAndSpeed;
        }

        /// <summary>
        ///     This method returns price of energy.
        /// </summary>
        public async Task<WindTurbineReport> HourlyComed5MinuteFeedReport(string turbineId)
        {
            var windTurbineReport = await PowerAndSpeedReport(turbineId);

            var client = new HourlyComedClient();

            var pricesFor5Minute = await client.GetHourlyComed5MinuteFeedInDateRange(DateTime.Now.AddDays(-7), DateTime.Now);
            pricesFor5Minute = pricesFor5Minute.OrderBy(price => price.MillisUTC).ToList();

            float sumPrice = 0;
            DateTime sumDate = DateTime.Now;
            int currentHour = 0;
            int sumCounter = 0;
            for (int i = 0; i < pricesFor5Minute.Count; i++)
            {
                TimeSpan time = TimeSpan.FromMilliseconds(pricesFor5Minute[i].MillisUTC);
                DateTime result = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                var currentDate = result.Add(time);

                if (currentDate.Hour != currentHour)
                {
                    float averagePriceForOneHour = (sumPrice / sumCounter) * 10;

                    var reportForDay = windTurbineReport.DailyWindTurbineReportList.
                                        SingleOrDefault(daily => daily.Date.Date == sumDate.Date);
                    if(reportForDay.PriceList == null)
                    {
                        reportForDay.PriceList = new List<float?>();
                    }
                    reportForDay.PriceList.Add(averagePriceForOneHour);

                    if (reportForDay.ProfitList == null)
                    {
                        reportForDay.ProfitList = new List<float?>();
                    }
                    reportForDay.ProfitList.Add(averagePriceForOneHour * reportForDay.WindTurbinePower[sumDate.Hour]);

                    sumPrice = 0;
                    sumCounter = 0;
                    currentHour = currentDate.Hour;
                }

                sumPrice += (float)pricesFor5Minute[i].Price;
                sumCounter++;
                sumDate = currentDate;
            }

            return windTurbineReport;
        }
    }
}
