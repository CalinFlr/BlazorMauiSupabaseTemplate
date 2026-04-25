using AppName.Application.Abstractions;
using AppName.Domain.Common;
using MediatR;

namespace AppName.Application.Auth.SocialLogin;

public sealed record StartSocialLoginCommand(
    SocialAuthProvider Provider,
    string RedirectUrl) : IRequest<Result<StartSocialLoginResponse>>;
