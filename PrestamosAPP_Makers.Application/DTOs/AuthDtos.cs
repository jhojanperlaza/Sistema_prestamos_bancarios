using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrestamosAPP_Makers.Application.DTOs
{
    public record RegistroUsuarioDto(string Correo, string Nombre, string Password, string Rol);
    public record LoginDto(string Correo, string Password);
    public record TokenResponse(string Token);
}
