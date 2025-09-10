using Microsoft.EntityFrameworkCore;
using PrestamosAPP_Makers.Application.Abstractions;
using PrestamosAPP_Makers.Domain.Entidades;
using PrestamosAPP_Makers.Infrastructure.Persistence;

namespace PrestamosAPP_Makers.Infrastructure.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly AppDbContext _db;
        public PrestamoRepository(AppDbContext db) => _db = db;

        public Task<Prestamo?> GetByIdAsync(Guid id, CancellationToken ct)
            => _db.Prestamos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

        public async Task<IReadOnlyList<Prestamo>> GetAllAsync(CancellationToken ct)
        {
            return await _db.Prestamos
                .AsNoTracking()
                .Include(p => p.Usuario)                 
                .OrderByDescending(p => p.CreadoEn)    
                .ToListAsync(ct);
        }


        public async Task<IReadOnlyList<Prestamo>> GetByEstadoAsync(PrestamoEstado estado, CancellationToken ct)
            => await _db.Prestamos.AsNoTracking().Where(x => x.Estado == estado).ToListAsync(ct);

        public async Task<IReadOnlyList<Prestamo>> GetByUsuarioAsync(Guid usuarioId, CancellationToken ct)
        {
            return await _db.Prestamos.AsNoTracking()
                .Where(x => x.UsuarioId == usuarioId)
                .ToListAsync(ct);
        }

        public Task AddAsync(Prestamo p, CancellationToken ct)
        { _db.Prestamos.Add(p); return Task.CompletedTask; }

        public Task UpdateAsync(Prestamo p, CancellationToken ct)
        { _db.Prestamos.Update(p); return Task.CompletedTask; }

        public async Task DeleteAsync(Guid id, CancellationToken ct)
        {
            var entity = await _db.Prestamos.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity != null) _db.Prestamos.Remove(entity);
        }
    }
}
