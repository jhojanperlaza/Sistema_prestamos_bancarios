using Microsoft.EntityFrameworkCore;
using PrestamosAPP_Makers.Application.Abstractions;
using PrestamosAPP_Makers.Domain.Entidades;
using PrestamosAPP_Makers.Infrastructure.Persistence;


namespace PrestamosAPP_Makers.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _db;
        public UsuarioRepository(AppDbContext db) => _db = db;

        public Task<Usuario?> GetByCorreoAsync(string correo, CancellationToken ct)
            => _db.Usuarios.FirstOrDefaultAsync(x => x.Correo == correo, ct);

        public Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct)
            => _db.Usuarios.FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task AddAsync(Usuario u, CancellationToken ct)
        { _db.Usuarios.Add(u); return Task.CompletedTask; }
    }
}
