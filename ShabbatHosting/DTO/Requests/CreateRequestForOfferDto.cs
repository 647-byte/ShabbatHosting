using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Requests
{
    public class CreateRequestForOfferDto:RequestDetailsDto
    {
        public int OfferId { get; set; }
    }
}
