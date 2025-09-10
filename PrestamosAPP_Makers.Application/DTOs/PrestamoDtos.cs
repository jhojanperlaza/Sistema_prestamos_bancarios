using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrestamosAPP_Makers.Application.DTOs
{
    public record CrearPrestamoDto(Guid UsuarioId, decimal Monto, int PlazoMeses, decimal TasaAnual);
    public record ActualizarPrestamoDto(decimal Monto, int PlazoMeses, decimal TasaAnual);
    public record CambiarEstadoPrestamoDto(Guid PrestamoId, bool Aprobar, string? Motivo = null);
    public record PrestamoDto(
        Guid Id,
        Guid UsuarioId,
        string? UsuarioCorreo,
        decimal Monto,
        int PlazoMeses,
        decimal TasaAnual,
        string Estado,
        DateTime CreatedAt
     );
}
