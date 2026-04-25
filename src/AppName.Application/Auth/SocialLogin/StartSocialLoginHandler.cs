using AppName.Application.Abstractions;
using AppName.Domain.Common;
using MediatR;

namespace AppName.Application.Auth.SocialLogin;

public sealed class StartSocialLoginHandler(IAuthService authService)
    : IRequestHandler<StartSocialLoginCommand, Result<StartSocialLoginResponse>>
{
    public async Task<Result<StartSocialLoginResponse>> Handle(StartSocialLoginCommand request, CancellationToken ct)
    {
        var result = await authService.GetSocialLoginUrlAsync(request.Provider, request.RedirectUrl, ct);

        if (result.IsSuccess)
        {
            return string.IsNullOrWhiteSpace(result.Value)
                ? Result<StartSocialLoginResponse>.Failure("Authentication service returned an empty URL.")
                : Result<StartSocialLoginResponse>.Success(new StartSocialLoginResponse(result.Value));
        }

        return result.ErrorType switch
        {
            ResultErrorType.Forbidden => Result<StartSocialLoginResponse>.Forbidden(result.Error ?? "Access denied."),
            ResultErrorType.Conflict => Result<StartSocialLoginResponse>.Conflict(result.Error ?? "Social sign-in conflict."),
            ResultErrorType.NotFound => Result<StartSocialLoginResponse>.NotFound(result.Error ?? "Provider not found."),
            _ => Result<StartSocialLoginResponse>.Failure(result.Error ?? "Social sign-in failed.")
        };
    }
}
