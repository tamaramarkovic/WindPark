using Microsoft.EntityFrameworkCore;
using WindPark.Database;
using WindPark.Models;
using WindPark.Models.DTO;

namespace WindPark.Services
{
    public class WindSpeedSettingsService
    {
        private readonly ApplicationDbContext _context;

        public WindSpeedSettingsService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        ///     This method enables update of wind speed.
        /// </summary>
        public async Task Update(UpdateWindSpeed updateWindSpeed)
        {
            if (updateWindSpeed.Min < 0 || updateWindSpeed.Full < 0 || updateWindSpeed.Max < 0)
            {
                throw new ArgumentException("Wind speed cannot contain a negative value.");
            }

            if (updateWindSpeed.Min > 100 || updateWindSpeed.Full > 100 || updateWindSpeed.Max > 100)
            {
                throw new ArgumentException("Wind speed cannot be more than 100 m/s.");
            }

            if (!(updateWindSpeed.Min < updateWindSpeed.Full && updateWindSpeed.Full < updateWindSpeed.Max))
            {
                throw new ArgumentException("Min < Full < Max");
            }

            var windSpeed = await _context.WindSpeedSettings.SingleAsync();

            if (windSpeed == null)
            {
                throw new Exception("Wind speed does not exist.");
            }

            windSpeed.Min = updateWindSpeed.Min;
            windSpeed.Full = updateWindSpeed.Full;
            windSpeed.Max = updateWindSpeed.Max;

            await _context.SaveChangesAsync();
        }

        /// <summary>
        ///     This method returns wind speed.
        /// </summary>
        public async Task<WindSpeedSettings> GetWindSpeed()
        {
            return await _context.WindSpeedSettings.SingleAsync();
        }
    }
}
