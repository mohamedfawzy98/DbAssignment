using DbAssignment.Mark.Requset;
using DbAssignment.Requset;
using FastEndpoints;
using FluentValidation;

namespace DbAssignment.Validators
{
    public class GetStudentValidator : Validator<GetStudentRequset>
    {
        public GetStudentValidator()
        {
            RuleFor(x => x.FirstName)
               .NotNull()
               .WithMessage("FirstName is required");

            RuleFor(x => x.LastName)
                .NotNull()
                .WithMessage("StudentId is required");
        }
    }
}
