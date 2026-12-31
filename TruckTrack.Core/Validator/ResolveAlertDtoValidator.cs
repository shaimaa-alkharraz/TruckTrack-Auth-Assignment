using FluentValidation;
using TruckTrack.Core.DTOs.Alerts;

namespace TruckTrack.Core.Validator
{
    public class ResolveAlertDtoValidator:AbstractValidator<ResolveAlertDto>
    {
        public ResolveAlertDtoValidator()
        {
            RuleFor(r => r.Note)
                .NotEmpty()
                .WithMessage("Resolution note is required.")
                .MaximumLength(500)
                .WithMessage("Note cannot exceed 500 characters.");
        }
    }
}
