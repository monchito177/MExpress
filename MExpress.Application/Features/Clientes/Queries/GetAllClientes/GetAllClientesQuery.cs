using MediatR;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Clientes.DTOs;

namespace MExpress.Application.Features.Clientes.Queries.GetAllClientes;

public class GetAllClientesQuery : IRequest<ApiResponse<List<ClienteDto>>>
{
    public bool? SoloActivos { get; set; } = true;
}
