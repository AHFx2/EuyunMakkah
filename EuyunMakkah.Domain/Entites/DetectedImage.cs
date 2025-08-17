using EuyunMakkah.Domain.Enums;
using EuyunMakkah.Domain.VlueObjects;

namespace EuyunMakkah.Domain.Entites;
public class DetectedImage
{
    public int Id { get; set; }
    public string Image { get; set; } = null!;
    public GarbageStatus Status { get; set; }
    public Location Location { get; set; } = null!;
    public DateTime DetectedDate { get; set; } 
}
