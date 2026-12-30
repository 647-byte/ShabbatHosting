using AutoMapper;
using BLL.Services.Interfaces;
using DAL.Entities;
using Common.Enums;
using DAL.Repositories.Interfaces;
using DTO.Offers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class OffersService:IOffersService
    {
        private readonly IOffersRepository _offersRepository;
        private readonly IOccasionsRepository _occasionsRepository;
        private readonly IRequestsRepository _requestsRepository;
        private readonly IMapper _mapper;
        public OffersService(IOffersRepository offersRepository, IOccasionsRepository occasionsRepository, IMapper mapper, IRequestsRepository requestsRepository)
        {
            this._offersRepository = offersRepository;
            this._occasionsRepository = occasionsRepository;
            _requestsRepository = requestsRepository;
            this._mapper = mapper;
        }
        private void ValidateOfferDetails(OfferDetailsDto dto)
        {
            if (!dto.HasFridayNight && !dto.HasSeudaShlishit && !dto.HasShabbatDay)
            {
                //לזרוק שגיאה שחייב לבחור זמן אירוח אחד לפחות
            }
            if (!dto.AcceptsFamily && !dto.AcceptsFemale && !dto.AcceptsMale)
            {
                //לזרוק שגיאה שחייב לפחות לבחור סוג אחד של מתארחים
            }
            if (dto.Capacity <= 0)
            {
                //לזרוק שגיאה שהכמות חייבת להיות לפחות 1
            }
        }
        public async Task<OfferDto?> GetOfferByIdAsync(int id)
        {
            var result=await _offersRepository.GetOfferByIdAsync(id);
            if (result == null)
            {
                //לטפל בשגיאה
            }
            return _mapper.Map<OfferDto?>(result);
            
        }
        public async Task<List<OfferDto>> GetOffersByHostAsync(int hostId)
        {
            var result = await _offersRepository.GetOffersByHostAsync(hostId);
            return _mapper.Map<List<OfferDto>>(result);
        }
        public async Task<List<OfferDto>> GetAvailableOffersAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var result = await _offersRepository.GetAvailableOffersAsync(today);
            return _mapper.Map<List<OfferDto>>(result);
        }
        public async Task<List<OfferDto>> AddOffersAsync(int hostId,CreateOfferDto dto)
        {
            ValidateOfferDetails(dto);
            var occasionIds = dto.OccasionIds.Distinct().ToList();
            if (occasionIds.Count == 0)
            {
                //לזרוק שגיאה שחייב לבחור לפחות מועד אחד
            }
            var occasions = await _occasionsRepository.GetOccasionsByIdsAsync(occasionIds);
            if (occasions.Count != occasionIds.Count)
            {
                //אחד המועדים לא נמצא
            }
            var today = DateOnly.FromDateTime(DateTime.Today);
            var taken = await _offersRepository.GetOccasionIdsWithHostOffersAsync(hostId, occasionIds);
            if (taken.Count > 0)
            {
                //כבר פרסמת הצעה לאחד המועדים
            }
            foreach (var occasion in occasions)
            {
                if (occasion.StartDate < today)
                {
                    //לזרוק שגיאה שהתאריך של המועד כבר עבר
                }
                if (dto.HasSeudaShlishit && occasion.OccasionType == OccasionType.YomTov)
                {
                    //לזרוק שגיאה שאין סעודה שלישית בחג שלא חל בשבת
                }             
            }
            List<Offer> offers = new();
            foreach(var occasionId in occasionIds)
            {
                var offer=_mapper.Map<Offer>(dto);
                offer.HostId=hostId;
                offer.OccasionId=occasionId;
                offers.Add(offer);
            }
            var saved = await _offersRepository.AddOffersAsync(offers);
            return _mapper.Map<List<OfferDto>>(saved);
        }
        public async Task<OfferDto> UpdateOfferAsync(int id,int hostId,UpdateOfferDto dto)
        {
            var offer = await _offersRepository.GetOfferByIdAsync(id);
            if (offer == null)
            {
                //לזרוק שגיאה שההצעה לא נמצאה
            }
            if (offer.HostId != hostId)
            {
                //אין לך גישה לעדכן את פרטי הצעה זו
            }
            if (offer.Status != OfferStatus.Open)
            {
                //  לזרוק שגיאה שלא ניתן לערוך הצעות שאינן פתוחות
            }
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (offer.Occasion.StartDate < today)
            {
                //לזרוק שגיאה שעבר זמן מועד ההצעה
            }
            if (dto.HasSeudaShlishit && offer.Occasion.OccasionType == OccasionType.YomTov)
            {
                //אין סעודה שלישית בחג שלא חל בשבת
            }
            ValidateOfferDetails(dto);
            _mapper.Map(dto,offer);
            offer.UpdatedAt = DateTime.UtcNow;
            await _offersRepository.SaveChangesAsync();
            return _mapper.Map<OfferDto>(offer);
        }
        public async Task CancelOfferAsync(int id, int hostId)
        {
            var offer = await _offersRepository.GetOfferByIdAsync(id);
            if (offer == null)
            {
                //לזרוק שגיאה שלא נמצאה ההצעה המבוקשת               
            }
            if (offer.HostId != hostId)
            {
                //לזרוק שגיאה שאין הרשאת גישה לבטל הצעה זו
            }
            if (offer.Status == OfferStatus.Cancelled)
            {
                //לזרוק שגיאה שההצעה כבר מבוטלת
            }
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (offer.Occasion.StartDate < today)
            {
                //לא ניתן לבטל הצעה שהתאריך שלה כבר עבר
            }
            offer.Status = OfferStatus.Cancelled;
            offer.UpdatedAt = DateTime.UtcNow;
            var requests = await _requestsRepository.GetRequestsForOfferByStatusesAsync(id,
                RequestStatus.Approved, RequestStatus.Invited, RequestStatus.Pending);
            foreach (var r in requests) 
            {
                r.Status = r.Status == RequestStatus.Approved ? RequestStatus.Cancelled : RequestStatus.Closed;
                r.UpdatedAt = DateTime.UtcNow;
            }
            await _offersRepository.SaveChangesAsync();
        }
    }
}
