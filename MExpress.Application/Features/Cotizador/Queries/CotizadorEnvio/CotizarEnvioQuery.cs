using MediatR;
using MExpress.Application.Common.Wrappers;
using MExpress.Application.Features.Cotizador.DTOs;

namespace MExpress.Application.Features.Cotizador.Queries.CotizadorEnvio;

public class CotizarEnvioQuery : IRequest<ApiResponse<CotizacionListDto>>
{
    // ── Ubigeo Origen ──────────────────────────────
    public string DepartamentoOrigen   { get; set; } = string.Empty;
    public string ProvinciaOrigen      { get; set; } = string.Empty;
    public string DistritoOrigen       { get; set; } = string.Empty;
    public string CodigoUbigeoOrigen   { get; set; } = string.Empty;

    // ── Ubigeo Destino ─────────────────────────────
    public string DepartamentoDestino  { get; set; } = string.Empty;
    public string ProvinciaDestino     { get; set; } = string.Empty;
    public string DistritoDestino      { get; set; } = string.Empty;
    public string CodigoUbigeoDestino  { get; set; } = string.Empty;

    // ── Paquete ────────────────────────────────────
    public decimal PesoKg          { get; set; }
    public decimal LargoCm         { get; set; }
    public decimal AnchoCm         { get; set; }
    public decimal AltoCm          { get; set; }
    public decimal ValorDeclarado  { get; set; }
}