using DbAssignment.Mark.Requset;
using DbAssignment.Requset;
using FastEndpoints;
using FluentValidation;

namespace DbAssignment.Validators
{
    public class RemoveStudentValidator : Validator<RemoveStudentRequset>
    {
        public RemoveStudentValidator()
        {
            RuleFor(x => x.Id)
              .NotNull()
              .WithMessage("Id is required");
             
        }
    }
}
