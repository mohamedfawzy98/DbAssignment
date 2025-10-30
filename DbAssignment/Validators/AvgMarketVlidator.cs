using DbAssignment.Mark.Requset;
using DbAssignment.Report.Requset;
using FastEndpoints;
using FluentValidation;
namespace DbAssignment.Validators
{
    public class AvgMarketVlidator : Validator<AvgMarksRequset>
    {
        public AvgMarketVlidator()
        {
            RuleFor(x => x.ClassId)
                .NotNull()
                .WithMessage("ClassId is required.")
                .GreaterThan(0)
                .WithMessage("ClassId must be greater than 0.");
        }
    }
}
