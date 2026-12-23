using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Occasions
{
    public class OccasionDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        // TODO: OccasionType - לשאול את המורה האם להגדיר Enums ב-DTO
       // public OccasionType OccasionType { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public TimeOnly? CandleLightingTime { get; set; }
        public TimeOnly? HavdalahTime { get; set; }
    }
}
