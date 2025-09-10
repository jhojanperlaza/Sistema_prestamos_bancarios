using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrestamosAPP_Makers.Application.DTOs;
using PrestamosAPP_Makers.Application.Services;
using PrestamosAPP_Makers.Domain.Entidades;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace PrestamosAPP_Makers.Server.Controllers
{
    [ApiController]
    [Route("api/prestamos")]
    [Authorize]
    public class PrestamosController : ControllerBase
    {
        private readonly IPrestamoService _svc;
        public PrestamosController(IPrestamoService svc) => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<PrestamoDto>>> GetAll(CancellationToken ct)
        {
            var prestamos = await _svc.GetAllAsync(ct);
            return Ok(prestamos);
        }

        [HttpGet("estado/{estado}")]
        public async Task<ActionResult<IReadOnlyList<Prestamo>>> GetByEstado(PrestamoEstado estado, CancellationToken ct)
            => Ok(await _svc.ListarPorEstadoAsync(estado, ct));

        [HttpGet("usuario/{usuarioId:guid}")]
        [Authorize]
        public async Task<ActionResult<IReadOnlyList<Prestamo>>> MisPrestamos(CancellationToken ct)
        {
            var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                   ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(sub, out var myId))
                return Unauthorized("Token sin 'sub' válido.");

            var data = await _svc.ListarPorUsuarioAsync(myId, ct);
            return Ok(data);
        }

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
        public async Task<ActionResult<Prestamo>> CambiarEstado([FromBody] CambiarEstadoPrestamoDto dto, CancellationToken ct)
            => Ok(await _svc.CambiarEstadoAsync(dto, ct));
    }
}
