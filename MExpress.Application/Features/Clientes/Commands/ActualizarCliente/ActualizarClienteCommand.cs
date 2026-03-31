using MediatR;
using MExpress.Application.Common.Wrappers;

namespace MExpress.Application.Features.Clientes.Commands.ActualizarCliente;

public class ActualizarClienteCommand : IRequest<ApiResponse<bool>>
{
    public Guid Id { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string NombreContacto { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? Ruc { get; set; }
}
