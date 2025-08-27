using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrestamosAPP_Makers.Domain.Entidades
{
    public class Prestamo
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UsuarioId { get; set; }
        public decimal Monto { get; set; }
        public int PlazoMeses { get; set; }
        public decimal TasaAnual { get; set; }
        public PrestamoEstado Estado { get; set; } = PrestamoEstado.Pendiente;
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        public DateTime? ActualizadoEn { get; set; }
        public Usuario? Usuario { get; set; }
    }

    public enum PrestamoEstado { Pendiente = 0, Aprobado = 1, Rechazado = 2 }
}
