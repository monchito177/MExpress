using MediatR;
using MExpress.Application.Common.Wrappers;
using MExpress.Domain.Enums;

namespace MExpress.Application.Features.Pedidos.Commands.CrearPedido;

public class CrearPedidoCommand : IRequest<ApiResponse<CrearPedidoResponse>>
{
    // Remitente
    public string NombreRemitente { get; set; } = string.Empty;
    public string TelefonoRemitente { get; set; } = string.Empty;
    public string DepartamentoOrigen { get; set; } = string.Empty;
    public string ProvinciaOrigen { get; set; } = string.Empty;
    public string DistritoOrigen { get; set; } = string.Empty;
    public string DireccionOrigen { get; set; } = string.Empty;
    public string? ReferenciaOrigen { get; set; }

    // Destinatario
    public string NombreDestinatario { get; set; } = string.Empty;
    public string TelefonoDestinatario { get; set; } = string.Empty;
    public string DepartamentoDestino { get; set; } = string.Empty;
    public string ProvinciaDestino { get; set; } = string.Empty;
    public string DistritoDestino { get; set; } = string.Empty;
    public string DireccionDestino { get; set; } = string.Empty;
    public string? ReferenciaDestino { get; set; }

    // Paquete
    public decimal PesoKg { get; set; }
    public decimal LargoCm { get; set; }
    public decimal AnchoCm { get; set; }
    public decimal AltoCm { get; set; }
    public string? DescripcionContenido { get; set; }
    public decimal ValorDeclarado { get; set; }

    // Servicio
    public TipoServicio TipoServicio { get; set; }
    public Guid ClienteId { get; set; }
    public string? Observaciones { get; set; }
}