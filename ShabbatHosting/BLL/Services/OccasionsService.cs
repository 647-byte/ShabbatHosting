using AutoMapper;
using BLL.Services.Interfaces;
using DAL.Repositories.Interfaces;
using DTO.Occasions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class OccasionsService:IOccasionsService
    {
        private readonly IOccasionsRepository _occasionsRepository;
        private readonly IMapper _mapper;
        public OccasionsService(IOccasionsRepository occasionsRepository,IMapper mapper)
        {
            _occasionsRepository = occasionsRepository;
            _mapper = mapper;
        }

        public async Task<List<OccasionDto>> GetOccasionsAsync()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            var occasions = await _occasionsRepository.GetOccasionsAsync(today);
            return _mapper.Map<List<OccasionDto>>(occasions);
        }
        public async Task<OccasionDto?> GetOccasionByIdAsync(int id)
        {
            var occasion = await _occasionsRepository.GetOccasionByIdAsync(id);
            return _mapper.Map<OccasionDto?>(occasion);
        }
    }
}
