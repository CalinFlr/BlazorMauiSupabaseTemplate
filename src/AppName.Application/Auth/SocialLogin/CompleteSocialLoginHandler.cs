using AppName.Application.Abstractions;
using AppName.Domain.Common;
using MediatR;

namespace AppName.Application.Auth.SocialLogin;

public sealed class CompleteSocialLoginHandler(IAuthService authService)
    : IRequestHandler<CompleteSocialLoginCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(CompleteSocialLoginCommand request, CancellationToken ct)
    {
        var result = await authService.CompleteSocialLoginAsync(request.CallbackUrl, ct);

        if (result.IsSuccess)
        {
            return Result<bool>.Success(result.Value);
        }

        return result.ErrorType switch
        {
            ResultErrorType.Forbidden => Result<bool>.Forbidden(result.Error ?? "Access denied."),
            ResultErrorType.Conflict => Result<bool>.Conflict(result.Error ?? "Social login callback conflict."),
            ResultErrorType.NotFound => Result<bool>.NotFound(result.Error ?? "Callback session not found."),
            _ => Result<bool>.Failure(result.Error ?? "Failed to complete social login.")
        };
    }
}
