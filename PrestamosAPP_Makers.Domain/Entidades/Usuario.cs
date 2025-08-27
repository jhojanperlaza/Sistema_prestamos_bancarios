using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrestamosAPP_Makers.Domain.Entidades
{
    public class Usuario
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Correo { get; set; } = default!;
        public string Nombre { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public string Rol { get; set; } = Roles.Cliente;
    }

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Cliente = "Cliente";
    }
}
