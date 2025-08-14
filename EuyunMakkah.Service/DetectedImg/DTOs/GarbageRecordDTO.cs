using EuyunMakkah.Domain.VlueObjects;

namespace EuyunMakkah.Service.DetectedImg.DTOs;

public class GarbageRecordDTO
{
    public int Id { get; set; }
    public string Status { get; set; } = null!;
    public string DetectedTime { get; set; } = null!;
}