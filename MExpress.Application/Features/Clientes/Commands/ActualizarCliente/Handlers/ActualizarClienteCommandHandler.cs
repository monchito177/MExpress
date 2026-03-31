using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Domain.Exceptions;

namespace MExpress.Application.Features.Clientes.Commands.ActualizarCliente.Handlers;

public class ActualizarClienteCommandHandler
    : IRequestHandler<ActualizarClienteCommand, ApiResponse<bool>>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActualizarClienteCommandHandler(
        IClienteRepository clienteRepository,
        IUnitOfWork unitOfWork)
    {
        _clienteRepository = clienteRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<bool>> Handle(
        ActualizarClienteCommand request,
        CancellationToken cancellationToken)
    {
        var cliente = await _clienteRepository
            .GetByIdAsync(request.Id, cancellationToken);

        if (cliente is null)
            throw new NotFoundException("Cliente", request.Id);

        cliente.Actualizar(
            request.RazonSocial,
            request.NombreContacto,
            request.Telefono,
            request.Ruc
        );

        _clienteRepository.Update(cliente);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true, "Cliente actualizado exitosamente.");
    }
}