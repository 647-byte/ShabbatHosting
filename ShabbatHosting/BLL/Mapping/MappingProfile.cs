using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Entities;
using DTO.Occasions;
using DTO.Offers;
using DTO.Requests;

namespace BLL.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile() 
        {
            CreateMap<Occasion, OccasionDto>();
            CreateMap<Offer,OfferDto>();
            CreateMap<CreateOfferDto, Offer>();
            CreateMap<UpdateOfferDto, Offer>();
            CreateMap<Request, RequestDto>()
                .ForMember(d=>d.OccasionType,o=>o.MapFrom(s=>s.Occasion.OccasionType));
            CreateMap<CreateGeneralRequestDto, Request>();
            CreateMap<UpdateGeneralRequestDto, Request>();
            CreateMap<CreateRequestForOfferDto,Request>();
            CreateMap<Request, ApprovedHostingDto>()
                .ForMember(d => d.OccasionType, o => o.MapFrom(s => s.Occasion.OccasionType));
        }
    }
}
