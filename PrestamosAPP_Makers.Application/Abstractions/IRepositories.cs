using PrestamosAPP_Makers.Domain.Entidades;

namespace PrestamosAPP_Makers.Application.Abstractions
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> GetByCorreoAsync(string correo, CancellationToken ct);
        Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct);
        Task AddAsync(Usuario u, CancellationToken ct);
    }

    public interface IPrestamoRepository
    {
        Task<Prestamo?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<IReadOnlyList<Prestamo>> GetAllAsync(CancellationToken ct);
        Task<IReadOnlyList<Prestamo>> GetByEstadoAsync(PrestamoEstado estado, CancellationToken ct);
        Task<IReadOnlyList<Prestamo>> GetByUsuarioAsync(Guid usuarioId, CancellationToken ct);
        Task AddAsync(Prestamo p, CancellationToken ct);
        Task UpdateAsync(Prestamo p, CancellationToken ct);
        Task DeleteAsync(Guid id, CancellationToken ct);
    }

    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken ct);
        Task<IDisposable> BeginTransactionAsync(CancellationToken ct);
    }
}
