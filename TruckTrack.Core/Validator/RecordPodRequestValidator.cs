using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validator
{
    public class RecordPodRequestValidator : AbstractValidator<RecordPodRequest>
    {
        public RecordPodRequestValidator()
        {
            RuleFor(x => x.ReceiverName).NotEmpty().MaximumLength(150);
        }
    }
}