using AutoMapper;
using BLL.Services.Interfaces;
using DAL.Entities;
using Common.Enums;
using DAL.Repositories.Interfaces;
using DTO.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class RequestsService: IRequestsService
    {
        private readonly IRequestsRepository _requestsRepository;
        private readonly IOffersRepository _offersRepository;
        private readonly IOccasionsRepository _occasionsRepository;
        private readonly IMapper _mapper;
        public RequestsService(IRequestsRepository requestsRepository, IMapper mapper,
            IOffersRepository offersRepository, IOccasionsRepository occasionsRepository)
        {
            _requestsRepository = requestsRepository;
            _offersRepository = offersRepository;
            _occasionsRepository = occasionsRepository;
            _mapper = mapper;
        }
        private void ValidateRequestDetails(RequestDetailsDto dto)
        {
            if (!dto.WantsFridayNight && !dto.WantsSeudaShlishit && !dto.WantsShabbatDay)
            {
                //לזרוק שגיאה שחייב לבחור זמן אירוח אחד לפחות
            }
            if (dto.PeopleCount <= 0)
            {
                //לזרוק שגיאה שהכמות חייבת להיות לפחות 1
            }
            if (!Enum.IsDefined(dto.GuestComposition))
            {
                //לזרוק שגיאה שסוג ההרכב לא קיים
            }
        }
        private void ValidateCanRespond(Request request, int userId)
        {
            // מי רשאי לבצע פעולה זו: בקשה ממתינה - המארח, הזמנה - האורח
            if (request.Status == RequestStatus.Pending)
            {
                if (request.Offer!.HostId != userId)
                {
                    //אין הרשאה, רק המארח יכול לבצע פעולה זו
                }
            }
            else if (request.Status == RequestStatus.Invited)
            {
                if (request.GuestId != userId)
                {
                    //אין הרשאה, רק האורח יכול לבצע פעולה זו
                }
            }
            else
            {
                //לא ניתן לבצע פעולה זו
            }
        }
        private bool IsCompositionAccepted(Offer offer, GuestComposition guestComposition)
        {
            switch (guestComposition)
            {
                case GuestComposition.Male:
                    return offer.AcceptsMale;
                case GuestComposition.Female:
                    return offer.AcceptsFemale;
                case GuestComposition.Family:
                    return offer.AcceptsFamily;
                default: 
                    return false;
            }
        }
        public async Task<List<RequestDto>> GetRequestsByGuestAsync(int guestId)
        {
            var requests = await _requestsRepository.GetRequestsByGuestAsync(guestId);
            return _mapper.Map<List<RequestDto>>(requests);
        }
        public async Task<List<RequestDto>> GetRequestsByOfferAsync(int offerId, int hostId)
        {
            //בהמשך לדאוג שה ID של המשתמש יגיע מהטוקן
            var requests = await _requestsRepository.GetRequestsByOfferAsync(offerId, hostId);
            return _mapper.Map<List<RequestDto>>(requests);
        }
        public async Task<List<RequestDto>> GetOpenGeneralRequestsAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var requests = await _requestsRepository.GetOpenGeneralRequestsAsync(today);
            return _mapper.Map<List<RequestDto>>(requests);
        }
        public async Task<List<ApprovedHostingDto>> GetApprovedRequestsByUserAsync(int userId)
        {
            var requests = await _requestsRepository.GetApprovedRequestsByUserAsync(userId);
            return _mapper.Map<List<ApprovedHostingDto>>(requests);
        }
        public async Task<List<RequestDto>> CreateGeneralRequestsAsync(int guestId, CreateGeneralRequestDto dto)
        {
            ValidateRequestDetails(dto);
            var occasionIds = dto.OccasionIds.Distinct().ToList();
            if (occasionIds.Count == 0)
            {
                //לזרוק שגיאה שלא נבחר אף מועד לאירוח
            }
            var today = DateOnly.FromDateTime(DateTime.Today);
            var occasions = await _occasionsRepository.GetOccasionsByIdsAsync(occasionIds);
            if (occasions.Count != occasionIds.Count)
            {
                //לזרוק שגיאה שאחד המועדים לא נמצא
            }
            var blocking = await _requestsRepository.GetBlockingRequestsForGuestAsync(guestId, occasionIds);
            foreach (var o in occasions)
            {
                if (o.StartDate < today)
                {
                    //לזרוק שגיאה שהתאריך של המוד כבר עבר
                }
                if (o.OccasionType == OccasionType.YomTov && dto.WantsSeudaShlishit)
                {
                    //לזרוק שגיאה שביום טוב אין סעודה שלישית
                }
            }
            if (blocking.Count > 0)
            {
                //כבר פרסמת בקשה עבור שבת זו או קיים לך אירוח מאושר לשבת זו
            }
            List<Request> requests = new();
            foreach (var occasionId in occasionIds)
            {
                var request = _mapper.Map<Request>(dto);
                request.Status = RequestStatus.Open;
                request.GuestId = guestId;
                request.OccasionId = occasionId;
                requests.Add(request);
            }
            var saved = await _requestsRepository.AddRequestsAsync(requests);
            return _mapper.Map<List<RequestDto>>(saved);
        }
        public async Task<RequestDto> CreateRequestForOfferAsync(int guestId, CreateRequestForOfferDto dto)
        {
            ValidateRequestDetails(dto);
            var offer = await _offersRepository.GetOfferByIdAsync(dto.OfferId);
            if (offer == null)
            {
                //ההצעה אינה נמצאת
            }
            if (offer.Status != OfferStatus.Open)
            {
                //ההצעה סגורה
            }
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (offer.Occasion.StartDate < today)
            {
                //ההצעה אינה תקפה
            }
            if (dto.WantsSeudaShlishit && offer.Occasion.OccasionType == OccasionType.YomTov)
            {
                //לא קיימת סעודה שלישית ביום טוב
            }
            if (!IsCompositionAccepted(offer, dto.GuestComposition))
            {
                //לזרוק שגיאה שההצעה לא מתאימה להרכב האורחים
            }
            if (await _requestsRepository.GuestHasActiveRequestForOfferAsync(guestId, dto.OfferId))
            {
                //כבר קיימת בקשה עבור הצעה זו
            }
            if (await _requestsRepository.GuestHasApprovedRequestForOccasionAsync(guestId, offer.OccasionId))
            {
                //כבר קיים לך אירוח מורשה אחר במועד זה
            }
            var request = _mapper.Map<Request>(dto);
            request.GuestId = guestId;
            request.OccasionId = offer.OccasionId;
            request.Status = RequestStatus.Pending;
            await _requestsRepository.AddRequestsAsync(new List<Request> { request });
            return _mapper.Map<RequestDto>(request);
        }
        public async Task<RequestDto> UpdateGeneralRequestAsync(int id, int guestId, UpdateGeneralRequestDto dto)
        {
            var request = await _requestsRepository.GetRequestByIdAsync(id);
            if (request == null)
            {
                //לזרוק שגיאה שהבקשה לא נמצאה
            }
            if (request.GuestId != guestId)
            {
                //אין לך גישה לעדכן את פרטי בקשה זו
            }
            if (request.Status != RequestStatus.Open)
            {
                //  לזרוק שגיאה שלא ניתן לערוך בקשות שאינן פתוחות
            }
            if (request.OfferId != null)
            {
                //ניתן לערוך רק בקשות כלליות
            }
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (request.Occasion.StartDate < today)
            {
                //לזרוק שגיאה שעבר זמן מועד הבקשה
            }
            if (dto.WantsSeudaShlishit && request.Occasion.OccasionType == OccasionType.YomTov)
            {
                //אין סעודה שלישית בחג שלא חל בשבת
            }
            ValidateRequestDetails(dto);
            _mapper.Map(dto, request);
            request.UpdatedAt = DateTime.UtcNow;
            await _requestsRepository.SaveChangesAsync();
            return _mapper.Map<RequestDto>(request);
        }
        public async Task<RequestDto> InviteAsync(int hostId, CreateInvitationDto dto)
        {
            var request = await _requestsRepository.GetRequestByIdAsync(dto.GeneralRequestId);
            if (request == null)
            {
                //לזרוק שגיאה שלא נמצאה הבקשה
            }
            if (request.Status != RequestStatus.Open || request.OfferId != null)
            {
                //לא ניתן להזמין בקשה שאינה פתוחה
            }
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (request.Occasion.StartDate < today)
            {
                //מועד הבקשה עבר
            }
            var offer = await _offersRepository.GetOfferByIdAsync(dto.OfferId);
            if (offer == null)
            {
                //לזרוק שגיאה שלא נמצאה ההצעה
            }
            if (offer.HostId != hostId)
            {
                //אין הרשאה, ניתן להזמין רק להצעות האישיות שלך
            }
            if (offer.OccasionId != request.OccasionId)
            {
                //ההצעה והבקשה למועדים שונים
            }
            if (offer.Status != OfferStatus.Open)
            {
                //לא ניתן ליצור אירוח להצעה שבוטלה או שקיים לה אירוח
            }
            if (!IsCompositionAccepted(offer, request.GuestComposition))
            {
                //לזרוק שגיאה שההצעה לא מתאימה להרכב האורחים
            }
            if (await _requestsRepository.GuestHasActiveRequestForOfferAsync(request.GuestId, offer.Id))
            {
                //כבר קיימת פנייה בין האורח להצעה
            }
            var invitation = new Request
            {
                GuestId = request.GuestId,
                OccasionId = request.OccasionId,
                OfferId = offer.Id,
                WantsFridayNight = request.WantsFridayNight,
                WantsShabbatDay = request.WantsShabbatDay,
                WantsSeudaShlishit = request.WantsSeudaShlishit,
                PeopleCount = request.PeopleCount,
                GuestComposition = request.GuestComposition,
                IncludesLodging = request.IncludesLodging,
                Source = RequestSource.HostInvite,
                Status = RequestStatus.Invited
            };
            await _requestsRepository.AddRequestsAsync(new List<Request> { invitation });
            return _mapper.Map<RequestDto>(invitation);

        }
        public async Task ApproveAsync(int id, int userId)
        {
            var request=await _requestsRepository.GetRequestByIdAsync(id);
            if (request == null)
            {
                //לזרוק שגיאה שהבקשה לא נמצאה
            }
            ValidateCanRespond(request, userId);
            var offer = request.Offer;
            if (offer.Status != OfferStatus.Open)
            {
                //ההצעה כבר תפוסה או בוטלה
            }
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (request.Occasion.StartDate < today)
            {
                //המועד כבר עבר
            }
            if (!IsCompositionAccepted(offer, request.GuestComposition))
            {
                //לזרוק שגיאה שההצעה לא מתאימה להרכב האורחים
            }
            if (await _requestsRepository.GuestHasApprovedRequestForOccasionAsync(request.GuestId, request.OccasionId))
            {
                //לאורח כבר יש אירוח מאושר במועד זה
            }
            // סוגרים את שאר הבקשות הפעילות להצעה הזו
            var otherOfferRequests = await _requestsRepository.GetRequestsForOfferByStatusesAsync(
    offer.Id, RequestStatus.Pending, RequestStatus.Invited);
            foreach (var other in otherOfferRequests.Where(r => r.Id != request.Id))
            {
                other.Status = RequestStatus.Closed;
                other.UpdatedAt = DateTime.UtcNow;
            }
            // סוגרים את שאר הבקשות הפעילות של האורח לאותו מועד, כולל הבקשה הכללית
            var otherGuestRequests = await _requestsRepository
                .GetActiveRequestsByGuestForOccasionAsync(request.GuestId, request.OccasionId);
            foreach (var other in otherGuestRequests.Where(r => r.Id != request.Id))
            {
                other.Status = RequestStatus.Closed;
                other.UpdatedAt = DateTime.UtcNow;
            }
            // מאשרים
            request.Status = RequestStatus.Approved;
            request.RespondedAt = DateTime.UtcNow;
            request.UpdatedAt = DateTime.UtcNow;
            offer.Status = OfferStatus.Booked;
            offer.UpdatedAt = DateTime.UtcNow;
            // שמירה אחת לכל השינויים יחד
            await _requestsRepository.SaveChangesAsync();
        }
        public async Task RejectAsync(int id,int userId)
        {
            var request = await _requestsRepository.GetRequestByIdAsync(id);
            if (request == null)
            {
                //לזרוק שגיאה שהבקשה לא נמצאה
            }
            ValidateCanRespond(request, userId);
            request.Status=RequestStatus.Rejected;
            request.RespondedAt= DateTime.UtcNow;
            request.UpdatedAt = DateTime.UtcNow;
            await _requestsRepository.SaveChangesAsync();
        }
        public async Task CancelAsync(int id, int userId)
        {
            var request=await _requestsRepository.GetRequestByIdAsync(id);
            if(request == null)
            {
                //הבקשה לא נמצאה
            }
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (request.Occasion.StartDate < today)
            {
                // לא ניתן לבטל בקשה שהמועד שלה כבר עבר
            }
            bool isGuest = request.GuestId == userId;
            bool isHost = request.Offer != null && request.Offer.HostId == userId;
            if (!isGuest && !isHost)
            {
                //אין הרשאה לבטל הצעה זו                
            }
            bool guestCanCancel = isGuest &&
                (request.Status == RequestStatus.Open
                || request.Status == RequestStatus.Pending
                || request.Status == RequestStatus.Approved);
            bool hostCanCancel = isHost &&
                (request.Status == RequestStatus.Invited
                || request.Status == RequestStatus.Approved);
            if (!guestCanCancel && !hostCanCancel)
            {
                //לא ניתן לבטל בקשה זו
            }
            bool wasApproved = request.Status == RequestStatus.Approved;
            request.Status = RequestStatus.Cancelled;
            request.UpdatedAt = DateTime.UtcNow;
            if (wasApproved)
            {
                request.Offer.Status = OfferStatus.Open;
                request.Offer.UpdatedAt = DateTime.UtcNow;
            }
            await _requestsRepository.SaveChangesAsync();
        }
    }
}
