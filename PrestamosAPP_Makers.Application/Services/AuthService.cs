using PrestamosAPP_Makers.Application.Abstractions;
using PrestamosAPP_Makers.Application.DTOs;
using PrestamosAPP_Makers.Domain.Entidades;
using System.Security.Cryptography;
using System.Text;


namespace PrestamosAPP_Makers.Application.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(RegistroUsuarioDto dto, CancellationToken ct);
        Task<TokenResponse> LoginAsync(LoginDto dto, CancellationToken ct);
    }

    public interface IJwtProvider { string CreateToken(Usuario u); }

    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarios;
        private readonly IJwtProvider _jwt;
        private readonly IUnitOfWork _uow;

        public AuthService(IUsuarioRepository usuarios, IJwtProvider jwt, IUnitOfWork uow)
        { _usuarios = usuarios; _jwt = jwt; _uow = uow; }

        public async Task RegisterAsync(RegistroUsuarioDto dto, CancellationToken ct)
        {
            var existing = await _usuarios.GetByCorreoAsync(dto.Correo, ct);
            if (existing is not null) throw new InvalidOperationException("El correo ya existe.");

            var u = new Usuario
            {
                Correo = dto.Correo,
                Nombre = dto.Nombre,
                PasswordHash = Hash(dto.Password),
                Rol = dto.Rol
            };

            await _usuarios.AddAsync(u, ct);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task<TokenResponse> LoginAsync(LoginDto dto, CancellationToken ct)
        {
            var u = await _usuarios.GetByCorreoAsync(dto.Correo, ct)
                ?? throw new UnauthorizedAccessException("Credenciales inválidas.");

            if (u.PasswordHash != Hash(dto.Password))
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            return new TokenResponse(_jwt.CreateToken(u));
        }

        private static string Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }
    }
}
