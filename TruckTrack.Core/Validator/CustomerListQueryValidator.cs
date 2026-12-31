using System;
using System.Linq;
using FluentValidation;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validator
{
    public class CustomerListQueryValidator : AbstractValidator<CustomerListQuery>
    {
        private static readonly string[] SortFields =
        {
            "id", "name", "phone", "email", "isActive"
        };

        public CustomerListQueryValidator()
        {
            RuleFor(query => query.Page)
                .GreaterThan(0)
                .WithMessage("Page must be greater than 0.");

            RuleFor(query => query.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("PageSize must be between 1 and 100.");

            RuleFor(query => query.SortBy)
                .Must(field => SortFields.Contains(
                    field, StringComparer.OrdinalIgnoreCase))
                .WithMessage("SortBy must be id, name, phone, email, or isActive.");

            RuleFor(query => query.SortDir)
                .Must(direction =>
                    string.Equals(direction, "asc", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(direction, "desc", StringComparison.OrdinalIgnoreCase))
                .WithMessage("SortDir must be asc or desc.");
        }
    }
}