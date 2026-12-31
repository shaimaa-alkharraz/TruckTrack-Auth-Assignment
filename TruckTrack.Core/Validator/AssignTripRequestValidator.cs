using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validator
{
    public class AssignTripRequestValidator : AbstractValidator<AssignTripRequest>
{
    public AssignTripRequestValidator()
    {
        RuleFor(x => x.TruckId).GreaterThan(0);
        RuleFor(x => x.DriverId).GreaterThan(0);
    }
}
}