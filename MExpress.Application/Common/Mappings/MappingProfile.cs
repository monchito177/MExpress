using AutoMapper;
using MExpress.Application.Features.Auth.DTOs;
using MExpress.Application.Features.Clientes.DTOs;
using MExpress.Application.Features.Motorizados.DTOs;
using MExpress.Application.Features.Pagos.DTOs;
using MExpress.Application.Features.Pedidos.DTOs;
using MExpress.Application.Features.Tracking.DTOs;
using MExpress.Domain.Entities;

namespace MExpress.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ── Cliente ──────────────────────────────────────────
        CreateMap<Cliente, ClienteDto>()
            .ForMember(d => d.TotalPedidos,
                o => o.MapFrom(s => s.Pedidos.Count));

        // ── Pedido ───────────────────────────────────────────
        CreateMap<Pedido, PedidoDto>()
            .ForMember(d => d.RazonSocialCliente,
                o => o.MapFrom(s => s.Cliente != null ? s.Cliente.RazonSocial : string.Empty))
            .ForMember(d => d.TipoServicio,
                o => o.MapFrom(s => s.TipoServicio.ToString()))
            .ForMember(d => d.Estado,
                o => o.MapFrom(s => s.Estado.ToString()))
            .ForMember(d => d.EstadoPago,
                o => o.MapFrom(s => s.EstadoPago.ToString()))
            .ForMember(d => d.PesoKg,
                o => o.MapFrom(s => s.Dimensiones.PesoKg))
            .ForMember(d => d.PesoFacturable,
                o => o.MapFrom(s => s.Dimensiones.PesoFacturable))
            .ForMember(d => d.DepartamentoOrigen,
                o => o.MapFrom(s => s.DireccionOrigen.Departamento))
            .ForMember(d => d.ProvinciaOrigen,
                o => o.MapFrom(s => s.DireccionOrigen.Provincia))
            .ForMember(d => d.DistritoOrigen,
                o => o.MapFrom(s => s.DireccionOrigen.Distrito))
            .ForMember(d => d.DireccionOrigen,
                o => o.MapFrom(s => s.DireccionOrigen.DireccionDetalle))
            .ForMember(d => d.DepartamentoDestino,
                o => o.MapFrom(s => s.DireccionDestino.Departamento))
            .ForMember(d => d.ProvinciaDestino,
                o => o.MapFrom(s => s.DireccionDestino.Provincia))
            .ForMember(d => d.DistritoDestino,
                o => o.MapFrom(s => s.DireccionDestino.Distrito))
            .ForMember(d => d.DireccionDestino,
                o => o.MapFrom(s => s.DireccionDestino.DireccionDetalle));

        // ── PedidoListDto (versión reducida para listados) ───
        CreateMap<Pedido, PedidoListDto>()
            .ForMember(d => d.TipoServicio,
                o => o.MapFrom(s => s.TipoServicio.ToString()))
            .ForMember(d => d.Estado,
                o => o.MapFrom(s => s.Estado.ToString()))
            .ForMember(d => d.EstadoPago,
                o => o.MapFrom(s => s.EstadoPago.ToString()))
            .ForMember(d => d.DistritoDestino,
                o => o.MapFrom(s => s.DireccionDestino.Distrito));

        // ── Tracking ─────────────────────────────────────────
        CreateMap<Tracking, TrackingDto>()
            .ForMember(d => d.Estado,
                o => o.MapFrom(s => s.Estado.ToString()))
            .ForMember(d => d.CodigoTracking,
                o => o.Ignore());

        // ── Motorizado ───────────────────────────────────────
        CreateMap<Motorizado, MotorizadoDto>();
    }
}