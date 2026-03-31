using MediatR;
using MExpress.Application.Common.Wrappers;

namespace MExpress.Application.Features.Clientes.Commands.RegistrarCliente;

public class RegistrarClienteCommand : IRequest<ApiResponse<RegistrarClienteResponse>>
{
    public string RazonSocial { get; set; } = string.Empty;
    public string NombreContacto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Ruc { get; set; }
    public bool EsEmprendedor { get; set; }
    public bool EsCorporativo { get; set; }
}