using MediatR;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Clientes.DTOs;

namespace MExpress.Application.Features.Clientes.Queries.GetClienteById;

public class GetClienteByIdQuery : IRequest<ApiResponse<ClienteDto>>
{
    public Guid Id { get; set; }
}
