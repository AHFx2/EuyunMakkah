using EuyunMakkah.Domain.VlueObjects;

namespace EuyunMakkah.Contract.DetectedImg.DTOs;

public class GarbageRecordDTO
{
    public int Id { get; set; }
    public Location Location { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string DetectedTime { get; set; } = null!;
}