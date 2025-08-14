using EuyunMakkah.Data.EntityFrameworkCore.Context;
using EuyunMakkah.Domain.Common.IRepositories;
using EuyunMakkah.Domain.Entites;
using EuyunMakkah.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EuyunMakkah.Data.Repositroies
{
    public class DetectedImageReposiotry : Repository<DetectedImage>, IDetectedImageReposiotry
    {
        public DetectedImageReposiotry(AppDbContext context) : base(context)
        {
        }

        public async Task<DetectedImage?> GetGarbageDetailByIdAsync(int id)
        {
            var image = await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            
            return image;
        }

        public async Task<DetectedImage?> GetImageByIdAsync(int id)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
