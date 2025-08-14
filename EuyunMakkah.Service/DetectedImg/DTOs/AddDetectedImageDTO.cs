namespace EuyunMakkah.Service.DetectedImg.DTOs;
public class AddDetectedImageDTO
{
    public string Image { get; set; }
    public DateTime DetectedDate { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

