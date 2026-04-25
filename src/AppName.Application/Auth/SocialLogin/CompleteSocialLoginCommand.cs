using AppName.Domain.Common;
using MediatR;

namespace AppName.Application.Auth.SocialLogin;

public sealed record CompleteSocialLoginCommand(string CallbackUrl) : IRequest<Result<bool>>;
