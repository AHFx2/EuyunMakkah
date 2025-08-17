using Drosy.Api.Commons.Responses;
using EuyunMakkah.API.Hubs;
using EuyunMakkah.Service.DetectedImg.DTOs;
using EuyunMakkah.Service.DetectedImg.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace EuyunMakkah.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetectedImagesController : ControllerBase
    {
        private readonly IDetectedImageService _detectedImageService;
        private readonly IHubContext<DetectionNotifierHub> _hubContext;

        public DetectedImagesController(IDetectedImageService detectedImageService, IHubContext<DetectionNotifierHub> hubContext)
        {
            _detectedImageService = detectedImageService;
            _hubContext = hubContext;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddDetectedImage([FromForm]AddDetectedImageDTO dto)
        {
            var result = await _detectedImageService.AddAsync(dto);
            if (result.IsSuccess)
            {
                var record = await _detectedImageService.GetGarbageRecordAsync(result.Value);
                if (record.IsSuccess)
                {
                    await _hubContext.Clients.All.SendAsync("RecivedGarbageRecord", record.Value);
                }
                return ApiResponseFactory.SuccessResponse("DetectedImage Saved Sunccfully");
            }
            
            return ApiResponseFactory.BadRequestResponse("AddDetectedImage", result.Error.Message);
        }

        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var result = await _detectedImageService.GetDashboardStatsAsync();
            if (result.IsSuccess)
                return ApiResponseFactory.SuccessResponse<DashboardStatusDTO>(result.Value);

            return ApiResponseFactory.BadRequestResponse("GetDashboardStats", result.Error.Message);
        }

        [HttpGet("records")]
        public async Task<IActionResult> GetGarbageRecords()
        {
            var result = await _detectedImageService.GetGarbageRecordsAsync();

            if (result.IsSuccess)
                return ApiResponseFactory.SuccessResponse(result.Value);

            return ApiResponseFactory.FromFailure(result, nameof(GetGarbageRecords));
        }

        [HttpGet("records/{id:int}")]
        public async Task<IActionResult> GetGarbageRecord(int id)
        {
            var result = await _detectedImageService.GetGarbageRecordAsync(id);

            if (result.IsSuccess)
                return ApiResponseFactory.SuccessResponse(result.Value);

            return ApiResponseFactory.FromFailure(result, nameof(GetGarbageDetail));
        }


        [HttpGet("records/details/{id:int}")]
        public async Task<IActionResult> GetGarbageDetail(int id)
        {
            var result = await _detectedImageService.GetGarbageDetailByIdAsync(id);

            if (result.IsSuccess)
                return ApiResponseFactory.SuccessResponse(result.Value);

            return ApiResponseFactory.FromFailure(result, nameof(GetGarbageDetail));
        }
    }
}
