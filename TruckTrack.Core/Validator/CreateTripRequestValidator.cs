using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validator
{
    public class CreateTripRequestValidator : AbstractValidator<CreateTripRequest>
{
    public CreateTripRequestValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0);

        RuleFor(x => x.Reference)
            .NotEmpty()
            .MaximumLength(30);

        RuleFor(x => x.PlannedStart)
            .NotEmpty();

        RuleFor(x => x.ExpectedArrival)
            .NotEmpty()
            .GreaterThan(x => x.PlannedStart)
            .WithMessage("ExpectedArrival must be after PlannedStart.");

        RuleFor(x => x.CustomerName)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.CustomerName));

        RuleFor(x => x.CustomerPhone)
            .MaximumLength(30)
            .When(x => !string.IsNullOrWhiteSpace(x.CustomerPhone));

        RuleFor(x => x.CustomerEmail)
            .EmailAddress()
            .MaximumLength(254)
            .When(x => !string.IsNullOrWhiteSpace(x.CustomerEmail));

        RuleFor(x => x.Stops)
            .NotEmpty()
            .WithMessage("At least one stop is required.");

        RuleForEach(x => x.Stops!)
            .ChildRules(stop => stop.RuleFor(s => s.ZoneId).GreaterThan(0));

        RuleFor(x => x.Stops)
            .Must(stops => stops!.Select(s => s.ZoneId).Distinct().Count() == stops!.Count)
            .When(x => x.Stops is { Count: > 0 })
            .WithMessage("The same zone cannot be added twice to a trip.");
    }
}


}