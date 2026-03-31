using MExpress.Domain.Entities;
namespace MExpress.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerarTokenCliente(Cliente cliente);
    string GenerarTokenMotorizado(Motorizado motorizado);
}