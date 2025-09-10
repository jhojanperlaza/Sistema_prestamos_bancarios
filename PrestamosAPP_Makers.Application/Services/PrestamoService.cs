using Microsoft.Extensions.Caching.Memory;
using PrestamosAPP_Makers.Application.Abstractions;
using PrestamosAPP_Makers.Application.DTOs;
using PrestamosAPP_Makers.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrestamosAPP_Makers.Application.Services
{
    public interface IPrestamoService
    {
        Task<Prestamo> CrearAsync(CrearPrestamoDto dto, CancellationToken ct);
        Task<IReadOnlyList<PrestamoDto>> GetAllAsync(CancellationToken ct);
        Task<Prestamo?> ObtenerAsync(Guid id, CancellationToken ct);
        Task<IReadOnlyList<Prestamo>> ListarPorEstadoAsync(PrestamoEstado estado, CancellationToken ct);
        Task<IReadOnlyList<Prestamo>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken ct);
        Task<Prestamo> ActualizarAsync(Guid id, ActualizarPrestamoDto dto, CancellationToken ct);
        Task EliminarAsync(Guid id, CancellationToken ct);
        Task<Prestamo> CambiarEstadoAsync(CambiarEstadoPrestamoDto dto, CancellationToken ct);
    }

    public class PrestamoService : IPrestamoService
    {
        private readonly IPrestamoRepository _repo;
        private readonly IUnitOfWork _uow;
        private readonly IMemoryCache _cache;

        public PrestamoService(IPrestamoRepository repo, IUnitOfWork uow, IMemoryCache cache)
        { _repo = repo; _uow = uow; _cache = cache; }

        private static string KeyPrestamo(Guid id) => $"prestamo:{id}";
        private static string KeyEstado(PrestamoEstado e) => $"prestamos:estado:{(int)e}";

        public async Task<IReadOnlyList<PrestamoDto>> GetAllAsync(CancellationToken ct)
        {
            var prestamos = await _repo.GetAllAsync(ct);
            return prestamos.Select(MapToDto).ToList();
        }

        private static PrestamoDto MapToDto(Prestamo p) =>
            new PrestamoDto(
                p.Id,
                p.UsuarioId,
                p.Usuario?.Correo,
                p.Monto,
                p.PlazoMeses,
                p.TasaAnual,
                p.Estado.ToString(),
                p.CreadoEn
            );

        public async Task<Prestamo> CrearAsync(CrearPrestamoDto dto, CancellationToken ct)
        {
            if (dto.Monto <= 0) throw new ArgumentException("Monto inválido");
            if (dto.PlazoMeses <= 0) throw new ArgumentException("Plazo inválido");
            try 
            {
                var p = new Prestamo
                {
                    UsuarioId = dto.UsuarioId,
                    Monto = dto.Monto,
                    PlazoMeses = dto.PlazoMeses,
                    TasaAnual = dto.TasaAnual
                };

                await _repo.AddAsync(p, ct);
                await _uow.SaveChangesAsync(ct);

                _cache.Remove(KeyEstado(PrestamoEstado.Pendiente));
                _cache.Set(KeyPrestamo(p.Id), p, TimeSpan.FromMinutes(5));
                return p;
            }
            catch (Exception ex) 
            {
                throw new ArgumentException("No fue posible crear el prestamo");
            }
        }

        public async Task<Prestamo?> ObtenerAsync(Guid id, CancellationToken ct)
            => await _cache.GetOrCreateAsync(KeyPrestamo(id), async e =>
            {
                e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                return await _repo.GetByIdAsync(id, ct);
            });

        public async Task<IReadOnlyList<Prestamo>> ListarPorEstadoAsync(PrestamoEstado estado, CancellationToken ct)
            => await _cache.GetOrCreateAsync(KeyEstado(estado), async e =>
            {
                e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2);
                return await _repo.GetByEstadoAsync(estado, ct);
            });

        public Task<IReadOnlyList<Prestamo>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken ct)
            => _repo.GetByUsuarioAsync(usuarioId, ct);

        public async Task<Prestamo> ActualizarAsync(Guid id, ActualizarPrestamoDto dto, CancellationToken ct)
        {
            var p = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("Préstamo no existe");
            if (p.Estado != PrestamoEstado.Pendiente) throw new InvalidOperationException("Solo préstamos pendientes se pueden editar");

            p.Monto = dto.Monto; p.PlazoMeses = dto.PlazoMeses; p.TasaAnual = dto.TasaAnual; p.ActualizadoEn = DateTime.UtcNow;
            await _repo.UpdateAsync(p, ct);
            await _uow.SaveChangesAsync(ct);

            _cache.Remove(KeyPrestamo(id));
            _cache.Remove(KeyEstado(PrestamoEstado.Pendiente));
            return p;
        }

        public async Task EliminarAsync(Guid id, CancellationToken ct)
        {
            await _repo.DeleteAsync(id, ct);
            await _uow.SaveChangesAsync(ct);
            _cache.Remove(KeyPrestamo(id));
            _cache.Remove(KeyEstado(PrestamoEstado.Pendiente));
        }

        public async Task<Prestamo> CambiarEstadoAsync(CambiarEstadoPrestamoDto dto, CancellationToken ct)
        {
            using var tx = await _uow.BeginTransactionAsync(ct);

            var p = await _repo.GetByIdAsync(dto.PrestamoId, ct) ?? throw new KeyNotFoundException("Préstamo no existe");
            if (p.Estado != PrestamoEstado.Pendiente)
                throw new InvalidOperationException("El préstamo ya fue procesado");

            p.Estado = dto.Aprobar ? PrestamoEstado.Aprobado : PrestamoEstado.Rechazado;
            p.ActualizadoEn = DateTime.UtcNow;

            await _repo.UpdateAsync(p, ct);
            await _uow.SaveChangesAsync(ct);

            (tx as IDisposable)?.Dispose();
            _cache.Remove(KeyPrestamo(p.Id));
            _cache.Remove(KeyEstado(PrestamoEstado.Pendiente));
            return p;
        }
    }
}
