using Microsoft.AspNetCore.Http;

namespace EuyunMakkah.Service.DetectedImg.DTOs;
public class AddDetectedImageDTO
{
    public IFormFile Image { get; set; }
    public DateTime DetectedDate { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

