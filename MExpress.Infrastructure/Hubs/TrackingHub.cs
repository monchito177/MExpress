using Microsoft.AspNetCore.SignalR;

namespace MExpress.Infrastructure.Hubs;

public class TrackingHub : Hub
{
    // El cliente se suscribe al grupo de su pedido
    public async Task SuscribirAPedido(string codigoTracking)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, codigoTracking);
    }

    // El cliente se desuscribe del grupo
    public async Task DesuscribirDePedido(string codigoTracking)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, codigoTracking);
    }

    // El motorizado envía su ubicación — se notifica a todos en el grupo
    public async Task EnviarUbicacion(
        string codigoTracking,
        double latitud,
        double longitud,
        string? eta = null)
    {
        await Clients.Group(codigoTracking).SendAsync(
            "RecibirUbicacion",
            new
            {
                latitud,
                longitud,
                eta,
                timestamp = DateTime.UtcNow
            }
        );
    }

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}