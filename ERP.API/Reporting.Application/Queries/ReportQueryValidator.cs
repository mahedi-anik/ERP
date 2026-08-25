using FluentValidation;

namespace Reporting.Application.Queries
{
    public class ReportQueryValidator : AbstractValidator<ReportQuery>
    {
        public ReportQueryValidator()
        {
            RuleFor(x => x.ReportName)
                .NotNull().NotEmpty();

            RuleFor(x => x.ReportType)
                .NotNull().NotEmpty();
        }
    }
}
