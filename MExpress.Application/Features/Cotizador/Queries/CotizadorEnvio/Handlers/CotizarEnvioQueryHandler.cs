using MediatR;
using MExpress.Application.Common.Interfaces;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Cotizador.DTOs;
using MExpress.Domain.Enums;
using MExpress.Domain.ValueObjects;

namespace MExpress.Application.Features.Cotizador.Queries.CotizadorEnvio.Handlers;

public class CotizarEnvioQueryHandler
    : IRequestHandler<CotizarEnvioQuery, ApiResponse<CotizacionListDto>>
{
    private readonly ITarifaRepository _tarifaRepository;

    public CotizarEnvioQueryHandler(ITarifaRepository tarifaRepository)
    {
        _tarifaRepository = tarifaRepository;
    }

    public async Task<ApiResponse<CotizacionListDto>> Handle(
        CotizarEnvioQuery request,
        CancellationToken cancellationToken)
    {
        var dimensiones = new Dimensiones(
            request.PesoKg,
            request.LargoCm,
            request.AnchoCm,
            request.AltoCm
        );

        var tiposServicio = Enum.GetValues<TipoServicio>();
        var cotizaciones = new List<CotizacionDto>();

        foreach (var tipo in tiposServicio)
        {
            var tarifa = await _tarifaRepository.GetTarifaAsync(
                tipo,
                request.DistritoOrigen,
                request.DistritoDestino,
                cancellationToken
            );

            if (tarifa is null || !tarifa.Activo)
                continue;

            var montoFlete = tarifa.CalcularFlete(dimensiones.PesoFacturable);
            var montoSeguro = CalcularSeguro(request.ValorDeclarado);

            cotizaciones.Add(new CotizacionDto
            {
                TipoServicio = tipo,
                TipoServicioDescripcion = ObtenerDescripcion(tipo),
                DistritoOrigen = request.DistritoOrigen,
                DistritoDestino = request.DistritoDestino,
                PesoKg = request.PesoKg,
                PesoFacturable = dimensiones.PesoFacturable,
                MontoFlete = montoFlete,
                MontoSeguro = montoSeguro,
                MontoTotal = montoFlete + montoSeguro,
                TiempoEstimado = ObtenerTiempoEstimado(tipo)
            });
        }

        if (cotizaciones.Count == 0)
            return ApiResponse<CotizacionListDto>.Failure(
                "No se encontraron tarifas disponibles para la ruta seleccionada.");

        return ApiResponse<CotizacionListDto>.Success(new CotizacionListDto
        {
            Cotizaciones = cotizaciones.OrderBy(c => c.MontoTotal).ToList()
        });
    }

    private static decimal CalcularSeguro(decimal valorDeclarado)
    {
        if (valorDeclarado <= 0) return 0;
        // 0.5% del valor declarado, mínimo S/ 2
        return Math.Max(2, valorDeclarado * 0.005m);
    }

    private static string ObtenerDescripcion(TipoServicio tipo) => tipo switch
    {
        TipoServicio.Regular          => "Envío Regular (1-3 días)",
        TipoServicio.Emprendedor      => "Tarifa Emprendedor (1-3 días)",
        TipoServicio.SameDay          => "Same Day (mismo día)",
        TipoServicio.RecojoADomicilio => "Recojo a Domicilio (1-3 días)",
        TipoServicio.PagoEnDestino    => "Pago en Destino (1-3 días)",
        TipoServicio.TarifaPower      => "Tarifa Power Corporativa (1-2 días)",
        _                             => tipo.ToString()
    };

    private static string ObtenerTiempoEstimado(TipoServicio tipo) => tipo switch
    {
        TipoServicio.SameDay          => "Mismo día",
        TipoServicio.TarifaPower      => "1-2 días hábiles",
        _                             => "1-3 días hábiles"
    };
}