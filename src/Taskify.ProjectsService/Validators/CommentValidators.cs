using FluentValidation;
using Taskify.Shared;

namespace Taskify.ProjectsService.Validators;

/// <summary>
/// Input validators for task comment endpoints.
/// </summary>
public class CreateCommentRequestValidator : AbstractValidator<CreateCommentRequest>
{
    public CreateCommentRequestValidator()
    {
        RuleFor(x => x.Body).NotEmpty().Must(b => !string.IsNullOrWhiteSpace(b)).MaximumLength(2000);
    }
}

public class UpdateCommentRequestValidator : AbstractValidator<UpdateCommentRequest>
{
    public UpdateCommentRequestValidator()
    {
        RuleFor(x => x.Body).NotEmpty().Must(b => !string.IsNullOrWhiteSpace(b)).MaximumLength(2000);
    }
}
