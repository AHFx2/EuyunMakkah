using EuyunMakkah.Service.DetectedImg.DTOs;
using FluentValidation;

namespace EuyunMakkah.Service.DetectedImg.Validators
{
    internal class AddDetectedImageDTOValidator : AbstractValidator<AddDetectedImageDTO>
    {
        public AddDetectedImageDTOValidator()
        {
            RuleFor(x => x.Image).NotNull().NotEmpty();
            RuleFor(x => x.DetectedDate).NotEmpty().NotEmpty().Must(x => x <= DateTime.Now);
            RuleFor(x => x.Latitude).NotEmpty().NotEmpty().Must(x => x >= -90 && x <= 90);
            RuleFor(x => x.Longitude).NotEmpty().NotEmpty().Must(x => x >= -180 && x <= 180);
        }
    }
}
