using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrestamosAPP_Makers.Application.DTOs;
using PrestamosAPP_Makers.Application.Services;
using PrestamosAPP_Makers.Domain.Entidades;

namespace PrestamosAPP_Makers.Server.Controllers
{
    [ApiController]
    [Route("api/prestamos")]
    [Authorize]
    public class PrestamosController : ControllerBase
    {
        private readonly IPrestamoService _svc;
        public PrestamosController(IPrestamoService svc) => _svc = svc;

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Prestamo>> Get(Guid id, CancellationToken ct)
            => Ok(await _svc.ObtenerAsync(id, ct));

        [HttpGet("estado/{estado}")]
        public async Task<ActionResult<IReadOnlyList<Prestamo>>> GetByEstado(PrestamoEstado estado, CancellationToken ct)
            => Ok(await _svc.ListarPorEstadoAsync(estado, ct));

        [HttpGet("usuario/{usuarioId:guid}")]
        public async Task<ActionResult<IReadOnlyList<Prestamo>>> GetByUsuario(Guid usuarioId, CancellationToken ct)
            => Ok(await _svc.ListarPorUsuarioAsync(usuarioId, ct));

        [HttpPost]
        public async Task<ActionResult<Prestamo>> Crear([FromBody] CrearPrestamoDto dto, CancellationToken ct)
            => Ok(await _svc.CrearAsync(dto, ct));

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Prestamo>> Actualizar(Guid id, [FromBody] ActualizarPrestamoDto dto, CancellationToken ct)
            => Ok(await _svc.ActualizarAsync(id, dto, ct));

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Eliminar(Guid id, CancellationToken ct)
        { await _svc.EliminarAsync(id, ct); return NoContent(); }

        [HttpPost("cambiar-estado")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<Prestamo>> CambiarEstado([FromBody] CambiarEstadoPrestamoDto dto, CancellationToken ct)
            => Ok(await _svc.CambiarEstadoAsync(dto, ct));
    }
}
