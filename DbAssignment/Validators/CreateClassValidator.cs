using DbAssignment.Class.Requset;
using DbAssignment.Mark.Requset;
using FastEndpoints;
using FluentValidation;

namespace DbAssignment.Validators
{
    public class CreateClassValidator : Validator<CreateClassRequset>
    {
        public CreateClassValidator()
        {
            RuleFor(x => x.Name)
             .NotNull()
             .WithMessage("FirstName is required");

            RuleFor(x => x.Teatcher)
                .NotNull()
                .WithMessage("StudentId is required");
        }
    }
}
