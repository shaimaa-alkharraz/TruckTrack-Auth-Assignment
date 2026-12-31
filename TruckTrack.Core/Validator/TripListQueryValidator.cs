using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validator
{
    public class TripListQueryValidator : AbstractValidator<TripListQuery>
    {
        public TripListQueryValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.Reference).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Reference));
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
            RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
            RuleFor(x => x).Must(x => x.From <= x.To)
                .When(x => x.From.HasValue && x.To.HasValue)
                .WithMessage("'From' must be before or equal to 'To'.");
        }
    }
}