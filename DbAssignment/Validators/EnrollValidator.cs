using DbAssignment.Enroll.Requset;
using DbAssignment.Mark.Requset;
using FastEndpoints;
using FluentValidation;

namespace DbAssignment.Validators
{
    public class EnrollValidator : Validator<EnrollRequset>
    {
        public EnrollValidator()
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
