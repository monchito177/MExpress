namespace MExpress.Domain.Enums;

public enum EstadoPedido
{
    Registrado       = 1,
    PendienteRecojo  = 2,
    Recogido         = 3,
    EnRuta           = 4,
    EnAlmacen        = 5,
    EnReparto        = 6,
    Entregado        = 7,
    Devuelto         = 8,
    Cancelado        = 9
}