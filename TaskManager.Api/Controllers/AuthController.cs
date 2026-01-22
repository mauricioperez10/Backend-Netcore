using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskManager.Api.DTOs;
using TaskManager.Core.Utilities;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TaskManagerDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(TaskManagerDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginRequest)
        {
            // ---------------------------------------------------------
            // PASO 1: Autenticación Básica (Usuario y Contraseña)
            // ---------------------------------------------------------
            var passHash = Encrypt.GetSHA256(loginRequest.Password);

            var user = await _context.Users
                .Where(u => u.NameUser == loginRequest.UserLogin && u.PasswordUser == passHash && u.UserStatusId == 1)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return Unauthorized("Credenciales incorrectas o usuario inactivo.");
            }

            // ---------------------------------------------------------
            // PASO 2: Validar Módulos Activos (UsersModules)
            // ---------------------------------------------------------
            // Buscamos solo los módulos donde StatusUsersModules sea TRUE (1)
            var activeModulesIds = await _context.UsersModules
                .Where(um => um.UserId == user.UserId && um.StatusUsersModules == true)
                .Select(um => um.ModuleId)
                .ToListAsync();

            if (activeModulesIds == null || !activeModulesIds.Any())
            {
                // Caso: Usuario existe, pero no tiene switch de acceso a ningún módulo activado.
                return Unauthorized("El usuario no tiene acceso a ningún módulo activo.");
            }

            // ---------------------------------------------------------
            // PASO 3: Validar Roles para esos Módulos (UsersModulesRoles)
            // ---------------------------------------------------------
            // Traemos los roles SOLO si el ModuleId está en la lista de módulos activos (activeModulesIds)
            var permissionsData = await _context.UsersModulesRoles
                .Include(umr => umr.Module)
                .Include(umr => umr.Role)
                .Where(umr => umr.UserId == user.UserId && activeModulesIds.Contains(umr.ModuleId))
                .ToListAsync();

            if (permissionsData == null || !permissionsData.Any())
            {
                // Caso solicitado: "ya posee un modulo pero no se le ha asignado ningun rol"
                return Unauthorized("El usuario posee módulos activos asignados, pero no tiene ningún rol configurado para acceder a ellos.");
            }

            // ---------------------------------------------------------
            // PASO 4: Formatear Respuesta (Solo Módulos y Roles Activos)
            // ---------------------------------------------------------
            // Aquí ya estamos seguros de que todo lo que enviamos es válido y activo
            var accessList = permissionsData
                .GroupBy(x => x.Module)
                .Select(g => new
                {
                    ModuleId = g.Key.ModuleId,
                    ModuleName = g.Key.TitleModule,
                    Roles = g.Select(r => new
                    {
                        RoleId = r.Role.RoleId,
                        RoleName = r.Role.TitleRole
                    }).ToList()
                })
                .ToList();

            // ---------------------------------------------------------
            // PASO 5: Generar Token
            // ---------------------------------------------------------
            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token = token,
                user = new
                {
                    id = user.UserId,
                    fullName = $"{user.FirstNames} {user.LastNames}",
                    username = user.NameUser
                },
                access = accessList
            });
        }

        private string GenerateJwtToken(TaskManager.Core.Entities.User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.NameUser),
                new Claim("NombreCompleto", $"{user.FirstNames} {user.LastNames}")
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(120),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}