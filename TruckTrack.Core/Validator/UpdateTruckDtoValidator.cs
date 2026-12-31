
using FluentValidation;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Validator
{
    public class UpdateTruckDtoValidator
        : AbstractValidator<UpdateTruckDto>
    {
        public UpdateTruckDtoValidator()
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

            RuleFor(x => x.Status)
                .IsInEnum();

            RuleFor(x => x.Status)
                .NotEqual(TruckStatus.OnTrip)
                .WithMessage(
                    "OnTrip status can only be set by the system.");
        }
    }
}
