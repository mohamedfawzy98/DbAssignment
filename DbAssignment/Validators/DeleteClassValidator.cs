using DbAssignment.Class.Requset;
using DbAssignment.Mark.Requset;
using FastEndpoints;
using FluentValidation;

namespace DbAssignment.Validators
{
    public class DeleteClassValidator : Validator<DeleteClassRequset>
    {
        public DeleteClassValidator()
        {
            RuleFor(x => x.Id)
             .NotNull()
             .WithMessage("ClassId is required");
        }
    }
}
