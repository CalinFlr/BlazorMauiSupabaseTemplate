using FluentValidation;

namespace AppName.Application.Auth.SocialLogin;

public sealed class StartSocialLoginValidator : AbstractValidator<StartSocialLoginCommand>
{
    public StartSocialLoginValidator()
    {
        RuleFor(x => x.Provider).IsInEnum();

        RuleFor(x => x.RedirectUrl)
            .NotEmpty().WithMessage("Redirect URL is required.")
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("Redirect URL must be an absolute URI.");
    }
}
