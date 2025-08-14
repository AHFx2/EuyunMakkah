using EuyunMakkah.Domain.Entites;
using EuyunMakkah.Domain.Enums;
using EuyunMakkah.Domain.VlueObjects;
using EuyunMakkah.Service.DetectedImg.DTOs;
using Mapster;

namespace EuyunMakkah.Service.DetectedImg
{
    public class DetectedImageMappingConfiguration : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<AddDetectedImageDTO, DetectedImage>()
                .Map(dest => dest.Image, src => src.Image)
              .Map(des => des.Location, src => new Location
              {
                  Latitude = src.Latitude,
                  Longitude = src.Longitude,
              });

            config.NewConfig<DetectedImage, GarbageRecordDTO>()
                .Map(dest => dest.Status, src => src.Status.ToString())
                .Map(dest => dest.DetectedTime, src => src.DetectedDate.ToString("yyyy-MM-dd HH:mm:ss"));


            config.NewConfig<DetectedImage, GarbageDetailDTO>()
                .Map(dest => dest.ImageBase64, src => src.Image)
                .Map(dest => dest.Status, src => src.Status.ToString())
                .Map(dest => dest.Location, src => new Location
                {
                    Latitude = src.Location.Latitude,
                    Longitude = src.Location.Longitude
                });
        }
    }
}
