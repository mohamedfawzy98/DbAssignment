using DbAssignment.Mark.Requset;
using FastEndpoints;
using FluentValidation;

namespace DbAssignment.Validators
{
    public class MarketValidator : Validator<MarkRequset>
    {
        public MarketValidator()
        {
            RuleFor(x => x.ClassId)
                .NotNull()
                .WithMessage("ClassId is required");

            RuleFor(x => x.StudentId)
                .NotNull()
                .WithMessage("StudentId is required");

        }
    }
}
