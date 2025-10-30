using DbAssignment.Report.Requset;
using FastEndpoints;
using FluentValidation;

namespace DbAssignment.Validators
{
    public class ReportRequestValidator : Validator<ReportRequset>
    {
        public ReportRequestValidator()
        {
            RuleFor(x => x.StudentId)
                .GreaterThan(0)
                .WithMessage("StudentId must be greater than 0.");
        }
    }
}
