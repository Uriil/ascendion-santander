namespace Santander.TestTask.Application.HackerNews.Queries.GetTopN;

public class GetTopNQueryValidator : AbstractValidator<GetTopNQuery>
{
    public GetTopNQueryValidator()
    {
        RuleFor(p => p.TopN)
            .LessThanOrEqualTo(p => 20)
            .WithMessage("TopN should be less than or equal to 20");
    }
}
