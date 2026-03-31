using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Domain.Entities;
using MExpress.Domain.Exceptions;
using MExpress.Domain.ValueObjects;

namespace MExpress.Application.Features.Pedidos.Commands.CrearPedido.Handlers;

public class CrearPedidoCommandHandler
    : IRequestHandler<CrearPedidoCommand, ApiResponse<CrearPedidoResponse>>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly ITarifaRepository _tarifaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CrearPedidoCommandHandler(
        IPedidoRepository pedidoRepository,
        IClienteRepository clienteRepository,
        ITarifaRepository tarifaRepository,
        IUnitOfWork unitOfWork)
    {
        _pedidoRepository = pedidoRepository;
        _clienteRepository = clienteRepository;
        _tarifaRepository = tarifaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<CrearPedidoResponse>> Handle(
        CrearPedidoCommand request,
        CancellationToken cancellationToken)
    {
        // Verificar que el cliente existe
        var cliente = await _clienteRepository
            .GetByIdAsync(request.ClienteId, cancellationToken);

        if (cliente is null)
            throw new NotFoundException("Cliente", request.ClienteId);

        // Obtener tarifa
        var dimensiones = new Dimensiones(
            request.PesoKg,
            request.LargoCm,
            request.AnchoCm,
            request.AltoCm
        );

        var tarifa = await _tarifaRepository.GetTarifaAsync(
            request.TipoServicio,
            request.DistritoOrigen,
            request.DistritoDestino,
            cancellationToken
        );

        if (tarifa is null)
            return ApiResponse<CrearPedidoResponse>.Failure(
                "No existe tarifa disponible para la ruta y tipo de servicio seleccionado.");

        var montoFlete = tarifa.CalcularFlete(dimensiones.PesoFacturable);
        var montoSeguro = request.ValorDeclarado > 0
            ? Math.Max(2, request.ValorDeclarado * 0.005m)
            : 0;

        // Construir direcciones
        var origen = new Direccion(
            request.DepartamentoOrigen,
            request.ProvinciaOrigen,
            request.DistritoOrigen,
            request.DireccionOrigen,
            request.ReferenciaOrigen,
            null, null
        );

        var destino = new Direccion(
            request.DepartamentoDestino,
            request.ProvinciaDestino,
            request.DistritoDestino,
            request.DireccionDestino,
            request.ReferenciaDestino,
            null, null
        );

        // Crear pedido
        var pedido = Pedido.Crear(
            request.ClienteId,
            request.NombreRemitente,
            request.TelefonoRemitente,
            origen,
            request.NombreDestinatario,
            request.TelefonoDestinatario,
            destino,
            dimensiones,
            request.TipoServicio,
            montoFlete,
            montoSeguro,
            request.ValorDeclarado,
            request.DescripcionContenido,
            request.Observaciones
        );

        await _pedidoRepository.AddAsync(pedido, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<CrearPedidoResponse>.Success(new CrearPedidoResponse
        {
            Id = pedido.Id,
            CodigoTracking = pedido.CodigoTracking,
            MontoFlete = pedido.MontoFlete,
            MontoSeguro = pedido.MontoSeguro,
            MontoTotal = pedido.MontoTotal,
            Estado = pedido.Estado.ToString()
        }, "Pedido creado exitosamente.");
    }
}
