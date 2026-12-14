using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using DTO.City;

namespace BLL.Services
{
    public class CityService : ICityService
    {
        private readonly ICityRepository _cityRepository;

        public CityService(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        public async Task<CityGetDto?> GetByIdAsync(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            return city == null ? null : MapToGetDto(city);
        }

        public async Task<List<CityGetDto>> GetAllAsync()
        {
            var cities = await _cityRepository.GetAllAsync();
            return cities.Select(MapToGetDto).ToList();
        }

        public async Task<CityGetDto> CreateAsync(CityCreateDto dto)
        {
            var normalizedName = dto.Name.Trim();
            var existing = await _cityRepository.GetByNameAsync(normalizedName);
            if (existing != null)
                throw new InvalidOperationException($"עיר בשם '{normalizedName}' כבר קיימת במערכת.");

            var created = await _cityRepository.AddAsync(new City
            {
                Name = normalizedName
            });

            return MapToGetDto(created);
        }

        public async Task<CityGetDto?> UpdateAsync(CityUpdateDto dto)
        {
            var normalizedName = dto.Name.Trim();
            var existingWithSameName = await _cityRepository.GetByNameAsync(normalizedName);
            if (existingWithSameName != null && existingWithSameName.Id != dto.Id)
                throw new InvalidOperationException($"עיר בשם '{normalizedName}' כבר קיימת במערכת.");

            var updated = await _cityRepository.UpdateAsync(new City
            {
                Id = dto.Id,
                Name = normalizedName
            });

            return updated == null ? null : MapToGetDto(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _cityRepository.DeleteAsync(id);
        }

        private static CityGetDto MapToGetDto(City city) => new()
        {
            Id = city.Id,
            Name = city.Name
        };
    }
}