using Drosy.Domain.Shared.ApplicationResults;
using EuyunMakkah.Service.DetectedImg.DTOs;

namespace EuyunMakkah.Service.DetectedImg.Interfaces
{
    public interface IDetectedImageService
    {
        Task<Result<int>> AddAsync(AddDetectedImageDTO dto);
        Task<Result<DashboardStatusDTO>> GetDashboardStatsAsync();
        Task<Result<List<GarbageRecordDTO>>> GetGarbageRecordsAsync();
        Task<Result<GarbageRecordDTO>> GetGarbageRecordAsync(int id);
        Task<Result<GarbageDetailDTO>> GetGarbageDetailByIdAsync(int id);
    }
}
