using EuyunMakkah.Domain.Entites;

namespace EuyunMakkah.Domain.Common.IRepositories
{
    public interface IDetectedImageReposiotry : IRepository<DetectedImage>
    {
        Task<DetectedImage?> GetGarbageDetailByIdAsync(int id);
        Task<DetectedImage?> GetImageByIdAsync(int id);
    }
}
