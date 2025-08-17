using Drosy.Domain.Shared.ApplicationResults;
using EuyunMakkah.Domain.Common.IRepositories;
using EuyunMakkah.Domain.Common.IUnitOfWork;
using EuyunMakkah.Domain.Entites;
using EuyunMakkah.Domain.Enums;
using EuyunMakkah.Domain.Shared.ErrorComponents;
using EuyunMakkah.Service.DetectedImg.DTOs;
using EuyunMakkah.Service.DetectedImg.Interfaces;
using EuyunMakkah.Service.ImagesHandelr;
using Mapster;
namespace EuyunMakkah.Service.DetectedImg
{
    public class DetectedImageService : IDetectedImageService
    {
        private readonly IDetectedImageReposiotry _detectedImageReposiotry;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ImageService _imageService;

        public DetectedImageService(IDetectedImageReposiotry detectedImageReposiotry, IUnitOfWork unitOfWork, ImageService imageService)
        {
            _detectedImageReposiotry = detectedImageReposiotry;
            _unitOfWork = unitOfWork;
            this._imageService = imageService;
        }

        public async Task<Result<int>> AddAsync(AddDetectedImageDTO dto)
        {
            try
            {

                var entity = dto.Adapt<DetectedImage>();
                entity.Image = await this._imageService.SaveImageAsync(dto.Image);
                await _detectedImageReposiotry.AddAsync(entity);
                return await _unitOfWork.SaveChangesAsync()? Result.Success(entity.Id) : Result.Failure<int>(AppError.EfCore.CanNotSaveChanges);
            }
            catch
            {
                return Result.Failure<int>(AppError.Common.Failure);
            }
        }

        public async Task<Result<DashboardStatusDTO>> GetDashboardStatsAsync()
        {
            try
            {
                var images = await _detectedImageReposiotry.GetAllAsync();

                if (images is null || !images.Any())
                    return Result.Failure<DashboardStatusDTO>(AppError.Common.NotFound);

                var total = images.Count();
                var processed = images.Count(x => x.Status == GarbageStatus.Processed);
                var unprocessed = total - processed;

                var stats = new DashboardStatusDTO
                {
                    TotalGarbges = total,
                    TotalProcessdGarbges = processed,
                    TotalUnProcessdGarbges = unprocessed
                };

                return Result.Success(stats);
            }
            catch
            {
                return Result.Failure<DashboardStatusDTO>(AppError.Common.Failure);
            }
        }

        public async Task<Result<List<GarbageRecordDTO>>> GetGarbageRecordsAsync()
        {
            try
            {
                var images = await _detectedImageReposiotry.GetAllAsync();

                if (images is null || !images.Any())
                    return Result.Failure<List<GarbageRecordDTO>>(AppError.Common.NotFound);

                var dtoList = images.Adapt<List<GarbageRecordDTO>>();

                return Result.Success(dtoList);
            }
            catch
            {
                return Result.Failure<List<GarbageRecordDTO>>(AppError.Common.Failure);
            }
        }

        public async Task<Result<GarbageDetailDTO>> GetGarbageDetailByIdAsync(int id)
        {
            try
            {
                var entity = await _detectedImageReposiotry.GetGarbageDetailByIdAsync(id);

                if (entity is null)
                    return Result.Failure<GarbageDetailDTO>(AppError.Common.NotFound);

                var dto = entity.Adapt<GarbageDetailDTO>();

                return Result.Success(dto);
            }
            catch
            {
                return Result.Failure<GarbageDetailDTO>(AppError.Common.Failure);
            }
        }

        public async Task<Result<GarbageRecordDTO>> GetGarbageRecordAsync(int id)
        {
            var result = await _detectedImageReposiotry.GetImageByIdAsync(id);
            var record = result.Adapt<GarbageRecordDTO>();
            return (result is not null) ? Result.Success(record) : Result.Failure<GarbageRecordDTO>(AppError.Common.NotFound);
        }
    }
}
