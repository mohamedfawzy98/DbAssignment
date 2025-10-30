using DbAssignment.Requset;
using FastEndpoints;
using FluentValidation;

namespace DbAssignment.Validators
{
    public class StudentRequsetValidator : Validator<StudentRequset>
    {
        public StudentRequsetValidator()
        {
            RuleFor(x => x.FirstName)
             .NotNull()
             .WithMessage("FirstName is required");

            RuleFor(x => x.LastName)
                .NotNull()
                .WithMessage("StudentId is required");

            RuleFor(x => x.Age)
                 .NotNull()
                 .WithMessage("Age is required")
                 .GreaterThanOrEqualTo(0)
                 .WithMessage("Age cannot be less than 0");

        }
    }
}
