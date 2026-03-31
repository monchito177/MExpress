using BCrypt.Net;
using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Auth.DTOs;

namespace MExpress.Application.Features.Auth.Commands.Login.Handlers;

public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiResponse<AuthResponseDto>>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IMotorizadoRepository _motorizadoRepository;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(
        IClienteRepository clienteRepository,
        IMotorizadoRepository motorizadoRepository,
        ITokenService tokenService)
    {
        _clienteRepository = clienteRepository;
        _motorizadoRepository = motorizadoRepository;
        _tokenService = tokenService;
    }

    public async Task<ApiResponse<AuthResponseDto>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        if (request.TipoUsuario == "Cliente")
        {
            var cliente = await _clienteRepository
                .GetByEmailAsync(request.Email, cancellationToken);

            if (cliente is null || !BCrypt.Net.BCrypt.Verify(request.Password, cliente.PasswordHash))
                return ApiResponse<AuthResponseDto>.Failure("Email o contraseña incorrectos.");

            if (!cliente.Activo)
                return ApiResponse<AuthResponseDto>.Failure("La cuenta está desactivada.");

            var token = _tokenService.GenerarTokenCliente(cliente);

            return ApiResponse<AuthResponseDto>.Success(new AuthResponseDto
            {
                UserId = cliente.Id,
                NombreCompleto = cliente.NombreContacto,
                Email = cliente.Email,
                Rol = "Cliente",
                Token = token,
                Expiracion = DateTime.UtcNow.AddHours(8)
            });
        }
        else
        {
            var motorizado = await _motorizadoRepository
                .GetByEmailAsync(request.Email, cancellationToken);

            if (motorizado is null || !BCrypt.Net.BCrypt.Verify(request.Password, motorizado.PasswordHash))
                return ApiResponse<AuthResponseDto>.Failure("Email o contraseña incorrectos.");

            if (!motorizado.Activo)
                return ApiResponse<AuthResponseDto>.Failure("La cuenta está desactivada.");

            var token = _tokenService.GenerarTokenMotorizado(motorizado);

            return ApiResponse<AuthResponseDto>.Success(new AuthResponseDto
            {
                UserId = motorizado.Id,
                NombreCompleto = motorizado.NombreCompleto,
                Email = motorizado.Email,
                Rol = "Motorizado",
                Token = token,
                Expiracion = DateTime.UtcNow.AddHours(8)
            });
        }
    }
}