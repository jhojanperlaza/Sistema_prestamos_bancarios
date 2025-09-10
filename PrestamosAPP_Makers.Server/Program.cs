using System;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using PrestamosAPP_Makers.Application.Abstractions;
using PrestamosAPP_Makers.Application.Services;
using PrestamosAPP_Makers.Infrastructure.Auth;
using PrestamosAPP_Makers.Infrastructure.Persistence;
using PrestamosAPP_Makers.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// EF Core SQL Server
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

// DI
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IPrestamoRepository, PrestamoRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPrestamoService, PrestamoService>();
builder.Services.AddSingleton<IJwtProvider, JwtProvider>();
builder.Services.AddMemoryCache();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (Vite 5173)
const string DevCors = "DevCors";
builder.Services.AddCors(opt =>
{
    opt.AddPolicy(DevCors, policy =>
        policy
            .WithOrigins(
                "http://localhost:5173",  // Vite
                "https://localhost:5173",
                "http://localhost:58109", // puerto aleatorio que muestra tu consola
                "https://localhost:58109"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
    );
});

// JWT
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

builder.Services.AddAuthorization(opt =>
    opt.AddPolicy("AdminOnly", p => p.RequireRole("Admin"))
);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors(DevCors);
app.UseAuthentication();
app.UseAuthorization();

// Manejo global de errores
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (UnauthorizedAccessException ex) { ctx.Response.StatusCode = 401; await ctx.Response.WriteAsJsonAsync(new { error = ex.Message }); }
    catch (KeyNotFoundException ex) { ctx.Response.StatusCode = 404; await ctx.Response.WriteAsJsonAsync(new { error = ex.Message }); }
    catch (InvalidOperationException ex) { ctx.Response.StatusCode = 409; await ctx.Response.WriteAsJsonAsync(new { error = ex.Message }); }
    catch (ArgumentException ex) { ctx.Response.StatusCode = 400; await ctx.Response.WriteAsJsonAsync(new { error = ex.Message }); }
    catch (Exception ex) { ctx.Response.StatusCode = 500; await ctx.Response.WriteAsJsonAsync(new { error = "Error interno", details = ex.Message }); }
});

app.MapControllers();

// Seed opcional: crea admin por defecto si no hay usuarios
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Si ya creaste la BD/tablas manualmente, usa EnsureCreated:
    await db.Database.EnsureCreatedAsync();

    if (!db.Usuarios.Any())
    {
        string Hash(string s)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(s)));
        }

        db.Usuarios.Add(new PrestamosAPP_Makers.Domain.Entidades.Usuario
        {
            Correo = "admin@makers.local",
            Nombre = "Admin",
            Rol = PrestamosAPP_Makers.Domain.Entidades.Roles.Admin,
            PasswordHash = Hash("Admin123*")
        });
        db.Usuarios.Add(new PrestamosAPP_Makers.Domain.Entidades.Usuario
        {
            Correo = "client@makers.local",
            Nombre = "Jhojan",
            Rol = PrestamosAPP_Makers.Domain.Entidades.Roles.Cliente,
            PasswordHash = Hash("Admin1234*")
        });

        await db.SaveChangesAsync();
    }
}
app.Run();
