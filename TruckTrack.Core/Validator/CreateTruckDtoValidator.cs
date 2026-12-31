
using FluentValidation;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validator
{
    public class CreateTruckDtoValidator
        : AbstractValidator<CreateTruckDto>
    {
        public CreateTruckDtoValidator()
        {
            RuleFor(x => x.PlateNumber)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.Model)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.CapacityTons)
                .GreaterThan(0)
                .PrecisionScale(10, 2, false);
        }
    }
}
