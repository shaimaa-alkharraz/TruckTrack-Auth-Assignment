using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validator
{
    public class CreateCustomerDtoValidator:AbstractValidator<CreateCustomerDto>
    {
        public CreateCustomerDtoValidator() 
        {
            //Name
            RuleFor(c => c.Name)
                .NotEmpty()
                .MaximumLength(150);
            //Phone
            RuleFor(c => c.Phone)
                .NotEmpty()
                .MaximumLength(20)
                .Matches(@"\A\+?[0-9]+\z")
                .WithMessage("Enter a phone number using digits and an optional leading +.");
            //Email
            RuleFor(c => c.Email)
                .NotEmpty()
                .MaximumLength(255)
                .EmailAddress();

        }
    }
}
