namespace MExpress.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    string? Rol { get; }
    bool IsAuthenticated { get; }
}