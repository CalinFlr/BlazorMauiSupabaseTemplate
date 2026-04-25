using FluentValidation;

namespace AppName.Application.Auth.SocialLogin;

public sealed class CompleteSocialLoginValidator : AbstractValidator<CompleteSocialLoginCommand>
{
    public CompleteSocialLoginValidator()
    {
        RuleFor(x => x.CallbackUrl)
            .NotEmpty().WithMessage("Callback URL is required.")
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("Callback URL must be an absolute URI.");
    }
}
