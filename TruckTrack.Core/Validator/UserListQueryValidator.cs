using System;
using System.Linq;
using FluentValidation;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validator
{
    public class UserListQueryValidator : AbstractValidator<UserListQuery>
    {
        private static readonly string[] SortFields =
        {
            "id", "name", "fullName", "email", "phone",
            "phoneNumber", "role", "roleId", "isActive"
        };

        public UserListQueryValidator()
        {
            RuleFor(query => query.Page)
                .GreaterThan(0)
                .WithMessage("Page must be greater than 0.");

            RuleFor(query => query.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("PageSize must be between 1 and 100.");

            RuleFor(query => query.SortBy)
                .Must(field => field is null ||
                    SortFields.Contains(field.Trim(), StringComparer.OrdinalIgnoreCase))
                .WithMessage($"SortBy must be one of: {string.Join(", ", SortFields)}.");

            RuleFor(query => query.SortDir)
                .Must(direction => direction is null ||
                    string.Equals(direction, "asc", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(direction, "desc", StringComparison.OrdinalIgnoreCase))
                .WithMessage("SortDir must be asc or desc.");
        }
    }
}