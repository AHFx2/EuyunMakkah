using Drosy.Domain.Shared.ApplicationResults;
using EuyunMakkah.Service.DetectedImg.DTOs;

namespace EuyunMakkah.Service.DetectedImg
{
    public interface IDetectedImageService
    {
        Task<Result> AddAsync(AddDetectedImageDTO dto);
        Task<Result<DashboardStatusDTO>> GetDashboardStatsAsync();
        Task<Result<List<GarbageRecordDTO>>> GetGarbageRecordsAsync();
        Task<Result<GarbageDetailDTO>> GetGarbageDetailByIdAsync(int id);
    }
}
