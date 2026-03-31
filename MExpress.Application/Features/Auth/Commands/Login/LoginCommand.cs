using MediatR;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Auth.DTOs;

namespace MExpress.Application.Features.Auth.Commands.Login;

public class LoginCommand : IRequest<ApiResponse<AuthResponseDto>>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string TipoUsuario { get; set; } = string.Empty; // "Cliente" o "Motorizado"
}