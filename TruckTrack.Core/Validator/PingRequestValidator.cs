using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validator
{
    public class PingRequestValidator : AbstractValidator<PingRequest>
{
    public PingRequestValidator()
    {
            RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90)
            .WithMessage("Latitude must be between -90 and 90.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180)
                .WithMessage("Longitude must be between -180 and 180.");

            // (0, 0) is Swagger's default value and lies in the ocean
            RuleFor(x => x.Longitude)
                .NotEqual(0)
                .When(x => x.Latitude == 0)
                .WithMessage("Location (0, 0) is not a valid position.");

            RuleFor(x => x.SpeedKmh)
                .InclusiveBetween(0, 250)
                .WithMessage("Speed must be between 0 and 250 km/h.");
        }
}
}