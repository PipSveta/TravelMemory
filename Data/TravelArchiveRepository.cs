using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using TravelMemory.Models;

namespace TravelMemory.Data
{
    public class TravelArchiveRepository : IDisposable
    {
        private readonly TravelMemoryDbContext _context;

        public TravelArchiveRepository()
        {
            _context = new TravelMemoryDbContext();
        }

        public bool CanConnect(out string errorMessage)
        {
            try
            {
                _context.Database.Connection.Open();
                _context.Database.Connection.Close();
                errorMessage = null;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public List<Country> GetCountriesWithCities()
        {
            return _context.Countries
                .Include(c => c.Cities)
                .OrderBy(c => c.Name)
                .ToList();
        }

        public Country AddCountry(string name, string isoCode)
        {
            var country = new Country
            {
                Name = name.Trim(),
                IsoCode = string.IsNullOrWhiteSpace(isoCode) ? null : isoCode.Trim().ToUpperInvariant(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Countries.Add(country);
            _context.SaveChanges();
            return country;
        }

        public City AddCity(int countryId, string name, string notes)
        {
            var city = new City
            {
                CountryId = countryId,
                Name = name.Trim(),
                Notes = notes,
                CreatedAt = DateTime.UtcNow
            };

            _context.Cities.Add(city);
            _context.SaveChanges();
            return city;
        }

        public VisitDate AddVisitDate(int cityId, DateTime visitDate, string title, string notes)
        {
            var entry = new VisitDate
            {
                CityId = cityId,
                VisitDateValue = visitDate.Date,
                Title = title,
                Notes = notes,
                CreatedAt = DateTime.UtcNow
            };

            _context.VisitDates.Add(entry);
            _context.SaveChanges();
            return entry;
        }

        public MediaItem AddMediaItem(int visitDateId, string mediaType, string filePath, string uploadedBy, string caption)
        {
            var item = new MediaItem
            {
                VisitDateId = visitDateId,
                MediaType = mediaType,
                FilePath = filePath,
                UploadedBy = uploadedBy,
                Caption = caption,
                CreatedAt = DateTime.UtcNow
            };

            _context.MediaItems.Add(item);
            _context.SaveChanges();
            return item;
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}