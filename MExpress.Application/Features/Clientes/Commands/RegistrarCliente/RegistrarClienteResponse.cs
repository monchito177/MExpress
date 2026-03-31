namespace MExpress.Application.Features.Clientes.Commands.RegistrarCliente;

public class RegistrarClienteResponse
{
    public Guid Id { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
