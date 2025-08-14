using Microsoft.EntityFrameworkCore;

namespace EuyunMakkah.Domain.VlueObjects
{
    [Owned]
    public class Location
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
