using EuyunMakkah.Contract.DetectedImg.DTOs;
using EuyunMakkah.Service.DetectedImg.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace EuyunMakkah.API.Hubs
{
    public interface IDetectionNotifierClient
    {
        Task<GarbageRecordDTO> GetDetectedGarbage(int id);
    }
    public class DetectionNotifierHub : IDetectionNotifierClient
    {
        private readonly IDetectedImageService _detectedImageService;
        public DetectionNotifierHub(IDetectedImageService detectedImageService)
        {
            _detectedImageService = detectedImageService;
        }
        public Task<GarbageRecordDTO> GetDetectedGarbage(int id)
        {
            return _detectedImageService.get
        }
    }
}
