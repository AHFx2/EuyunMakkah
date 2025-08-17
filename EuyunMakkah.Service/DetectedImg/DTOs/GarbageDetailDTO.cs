using EuyunMakkah.Domain.VlueObjects;

namespace EuyunMakkah.Service.DetectedImg.DTOs;

public class GarbageDetailDTO
{
    public string Image { get; set; } = null!;
    public string Status { get; set; } = null!;     
    public Location Location { get; set; } = null!; 
}

