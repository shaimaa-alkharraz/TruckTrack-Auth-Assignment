using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using static TruckTrack.Core.DTOs.TripReportDto;

namespace TruckTrack.Core.Validator
{

    public class TripReportQueryValidator : AbstractValidator<TripReportQuery>
    {
        public TripReportQueryValidator()
        {
            RuleFor(x => x.To).GreaterThanOrEqualTo(x => x.From)
                .WithMessage("'To' must be on or after 'From'.");
            RuleFor(x => x).Must(x => (x.To - x.From).TotalDays <= 366)
                .WithMessage("Date range cannot exceed one year.");
            RuleFor(x => x.Format).Must(f => f is "xlsx" or "pdf")
                .WithMessage("Format must be 'xlsx' or 'pdf'.");
        }
    }
}