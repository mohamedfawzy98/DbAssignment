using DbAssignment.Class.Requset;
using DbAssignment.Mark.Requset;
using FastEndpoints;
using FluentValidation;

namespace DbAssignment.Validators
{
    public class GetAllClassValidator : Validator<GetAllClassRequset>
    {
        public GetAllClassValidator()
        {
            RuleFor(x => x.Teatcher)
               .NotNull()
               .WithMessage("FirstName is required");

            RuleFor(x => x.Name)
                .NotNull()
                .WithMessage("StudentId is required");
        }
    }
}
