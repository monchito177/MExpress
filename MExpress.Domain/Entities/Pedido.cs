using MExpress.Domain.Enums;
using MExpress.Domain.Exceptions;
using MExpress.Domain.ValueObjects;

namespace MExpress.Domain.Entities;

public class Pedido
{
    public Guid Id { get; private set; }
    public string CodigoTracking { get; private set; } = string.Empty;
    public Guid ClienteId { get; private set; }
    public Cliente? Cliente { get; private set; }
    public Guid? MotorizadoId { get; private set; }
    public Motorizado? Motorizado { get; private set; }

    // Remitente
    public string NombreRemitente { get; private set; } = string.Empty;
    public string TelefonoRemitente { get; private set; } = string.Empty;
    public Direccion DireccionOrigen { get; private set; } = null!;

    // Destinatario
    public string NombreDestinatario { get; private set; } = string.Empty;
    public string TelefonoDestinatario { get; private set; } = string.Empty;
    public Direccion DireccionDestino { get; private set; } = null!;

    // Paquete
    public Dimensiones Dimensiones { get; private set; } = null!;
    public string? DescripcionContenido { get; private set; }
    public decimal ValorDeclarado { get; private set; }

    // Servicio y montos
    public TipoServicio TipoServicio { get; private set; }
    public decimal MontoFlete { get; private set; }
    public decimal MontoSeguro { get; private set; }
    public decimal MontoTotal { get; private set; }

    // Estado
    public EstadoPedido Estado { get; private set; }
    public EstadoPago EstadoPago { get; private set; }
    public DateTime FechaRegistro { get; private set; }
    public DateTime? FechaEntregaEstimada { get; private set; }
    public DateTime? FechaEntregaReal { get; private set; }
    public string? Observaciones { get; private set; }

    private readonly List<Tracking> _trackings = [];
    public IReadOnlyCollection<Tracking> Trackings => _trackings.AsReadOnly();

    private Pedido() { }

    public static Pedido Crear(
        Guid clienteId,
        string nombreRemitente,
        string telefonoRemitente,
        Direccion direccionOrigen,
        string nombreDestinatario,
        string telefonoDestinatario,
        Direccion direccionDestino,
        Dimensiones dimensiones,
        TipoServicio tipoServicio,
        decimal montoFlete,
        decimal montoSeguro,
        decimal valorDeclarado,
        string? descripcionContenido = null,
        string? observaciones = null)
    {
        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            CodigoTracking = GenerarCodigoTracking(),
            ClienteId = clienteId,
            NombreRemitente = nombreRemitente,
            TelefonoRemitente = telefonoRemitente,
            DireccionOrigen = direccionOrigen,
            NombreDestinatario = nombreDestinatario,
            TelefonoDestinatario = telefonoDestinatario,
            DireccionDestino = direccionDestino,
            Dimensiones = dimensiones,
            TipoServicio = tipoServicio,
            MontoFlete = montoFlete,
            MontoSeguro = montoSeguro,
            MontoTotal = montoFlete + montoSeguro,
            ValorDeclarado = valorDeclarado,
            DescripcionContenido = descripcionContenido,
            Observaciones = observaciones,
            Estado = EstadoPedido.Registrado,
            EstadoPago = tipoServicio == TipoServicio.PagoEnDestino
                ? EstadoPago.PagoEnDestino
                : EstadoPago.Pendiente,
            FechaRegistro = DateTime.UtcNow
        };

        pedido._trackings.Add(
            Tracking.Crear(pedido.Id, EstadoPedido.Registrado, "Pedido registrado en el sistema")
        );

        return pedido;
    }

    public void ActualizarEstado(EstadoPedido nuevoEstado, string? descripcion = null,
        double? latitud = null, double? longitud = null)
    {
        if (Estado == EstadoPedido.Entregado)
            throw new BusinessRuleException("No se puede modificar un pedido ya entregado.");

        if (Estado == EstadoPedido.Cancelado)
            throw new BusinessRuleException("No se puede modificar un pedido cancelado.");

        Estado = nuevoEstado;

        _trackings.Add(Tracking.Crear(
            Id,
            nuevoEstado,
            descripcion ?? nuevoEstado.ToString(),
            latitud,
            longitud
        ));

        if (nuevoEstado == EstadoPedido.Entregado)
        {
            FechaEntregaReal = DateTime.UtcNow;
            EstadoPago = TipoServicio == TipoServicio.PagoEnDestino
                ? EstadoPago.Pagado
                : EstadoPago;
        }
    }

    public void AsignarMotorizado(Guid motorizadoId)
    {
        if (Estado != EstadoPedido.PendienteRecojo && Estado != EstadoPedido.Registrado)
            throw new BusinessRuleException("Solo se puede asignar motorizado a pedidos pendientes de recojo.");

        MotorizadoId = motorizadoId;
        ActualizarEstado(EstadoPedido.EnRuta, "Pedido asignado a motorizado en camino");
    }

    public void Cancelar(string motivo)
    {
        if (Estado == EstadoPedido.Entregado)
            throw new BusinessRuleException("No se puede cancelar un pedido ya entregado.");

        if (Estado == EstadoPedido.EnReparto)
            throw new BusinessRuleException("No se puede cancelar un pedido que ya está en reparto.");

        Estado = EstadoPedido.Cancelado;
        Observaciones = motivo;
        _trackings.Add(Tracking.Crear(Id, EstadoPedido.Cancelado, $"Cancelado: {motivo}"));
    }

    public void EstablecerFechaEntregaEstimada(DateTime fecha)
    {
        FechaEntregaEstimada = fecha;
    }

    public void MarcarPagado()
    {
        if (EstadoPago == EstadoPago.Pagado)
            throw new BusinessRuleException("El pedido ya está marcado como pagado.");

        EstadoPago = EstadoPago.Pagado;
    }

    private static string GenerarCodigoTracking()
    {
        var prefijo = "MEX";
        var fecha = DateTime.UtcNow.ToString("yyMMdd");
        var aleatorio = new Random().Next(10000, 99999);
        return $"{prefijo}{fecha}{aleatorio}";
    }
}