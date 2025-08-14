namespace EuyunMakkah.Contract.DetectedImg.DTOs;
public class AddDetectedImageDTO
{
    public byte[] Image { get; set; }
    public DateTime DetectedDate { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
