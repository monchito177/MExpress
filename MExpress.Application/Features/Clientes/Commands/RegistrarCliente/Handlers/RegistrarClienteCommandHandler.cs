using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Domain.Entities;

namespace MExpress.Application.Features.Clientes.Commands.RegistrarCliente.Handlers;

public class RegistrarClienteCommandHandler
    : IRequestHandler<RegistrarClienteCommand, ApiResponse<RegistrarClienteResponse>>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarClienteCommandHandler(
        IClienteRepository clienteRepository,
        IUnitOfWork unitOfWork)
    {
        _clienteRepository = clienteRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<RegistrarClienteResponse>> Handle(
        RegistrarClienteCommand request,
        CancellationToken cancellationToken)
    {
        var existeEmail = await _clienteRepository
            .ExisteEmailAsync(request.Email, cancellationToken);

        if (existeEmail)
            return ApiResponse<RegistrarClienteResponse>
                .Failure("Ya existe un cliente registrado con ese email.");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var cliente = Cliente.Crear(
            request.RazonSocial,
            request.NombreContacto,
            request.Email,
            request.Telefono,
            passwordHash,
            request.Ruc,
            request.EsEmprendedor,
            request.EsCorporativo
        );

        await _clienteRepository.AddAsync(cliente, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<RegistrarClienteResponse>.Success(new RegistrarClienteResponse
        {
            Id = cliente.Id,
            RazonSocial = cliente.RazonSocial,
            Email = cliente.Email
        }, "Cliente registrado exitosamente.");
    }
}