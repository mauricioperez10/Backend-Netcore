using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.DTOs;
using TaskManager.Core.Utilities; // Para Encrypt
using TaskManager.Infrastructure.Data;

namespace TaskManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Requiere Token para todo
    public class UsersController : ControllerBase
    {
        private readonly TaskManagerDbContext _context;

        public UsersController(TaskManagerDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. LISTAR USUARIOS
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Include(u => u.UserStatus)
                .Select(u => new
                {
                    u.UserId,
                    u.NameUser,
                    u.FirstNames,
                    u.LastNames,
                    u.UserLogin,
                    u.CreatedAt,
                    u.UserModify,
                    u.ModifyAt,
                    Status = new
                    {
                        Id = u.UserStatusId,
                        Name = u.UserStatus.TitleStatus
                    }
                })
                .ToListAsync();

            return Ok(users);
        }

        // ==========================================
        // 2. CREAR USUARIO
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDto dto)
        {
            // A. VALIDACIÓN DE LONGITUD (NUEVO)
            if (string.IsNullOrEmpty(dto.NameUser) || dto.NameUser.Length < 8 || dto.NameUser.Length > 20)
            {
                return BadRequest("El nombre de usuario debe tener entre 8 y 20 caracteres.");
            }

            // B. Validar que el NameUser no exista ya (Duplicados)
            var exists = await _context.Users.AnyAsync(u => u.NameUser == dto.NameUser);
            if (exists)
            {
                return BadRequest($"El usuario '{dto.NameUser}' ya existe. Por favor elige otro.");
            }

            // C. Encriptar Contraseña
            string passwordHash = Encrypt.GetSHA256(dto.Password);

            // D. Obtener usuario actual del Token (Auditoria)
            string currentUser = User.Identity?.Name ?? "Anonymous";

            // E. Crear Entidad
            var newUser = new TaskManager.Core.Entities.User
            {
                NameUser = dto.NameUser,
                PasswordUser = passwordHash,
                FirstNames = dto.FirstNames,
                LastNames = dto.LastNames,
                UserStatusId = 1, // 1 = Activo por defecto
                UserLogin = currentUser,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuario creado exitosamente", userId = newUser.UserId });
        }

        // ==========================================
        // 3. EDITAR USUARIO (PUT)
        // ==========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateDto dto)
        {
            // A. VALIDACIÓN DE LONGITUD (NUEVO)
            if (string.IsNullOrEmpty(dto.NameUser) || dto.NameUser.Length < 8 || dto.NameUser.Length > 20)
            {
                return BadRequest("El nombre de usuario debe tener entre 8 y 20 caracteres.");
            }

            // B. Buscar usuario
            var user = await _context.Users.FindAsync(id);

            // C. Validaciones de existencia y estado
            if (user == null) return NotFound("Usuario no encontrado.");

            if (user.UserStatusId == 2) // 2 = Anulado
                return BadRequest("No se puede editar un usuario que está ANULADO (Inactivo).");

            // D. Validar que el nuevo nombre no pertenezca a OTRO usuario (Duplicados al editar)
            var nameTaken = await _context.Users
                .AnyAsync(u => u.NameUser == dto.NameUser && u.UserId != id);

            if (nameTaken) return BadRequest($"El nombre de usuario '{dto.NameUser}' ya está en uso por otra persona.");

            // E. Obtener auditoría
            string currentUser = User.Identity?.Name ?? "Anonymous";

            // F. Actualizar campos
            user.NameUser = dto.NameUser;
            user.FirstNames = dto.FirstNames;
            user.LastNames = dto.LastNames;

            // G. Actualizar contraseña SOLO si se envió una nueva
            if (!string.IsNullOrEmpty(dto.Password))
            {
                user.PasswordUser = Encrypt.GetSHA256(dto.Password);
            }

            // H. Auditoría de Modificación
            user.UserModify = currentUser;
            user.ModifyAt = DateTime.Now;

            // I. Guardar
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuario actualizado correctamente." });
        }

        // ==========================================
        // 4. ANULAR USUARIO (DELETE Lógico)
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            // A. Buscar usuario
            var user = await _context.Users.FindAsync(id);

            // B. Validaciones
            if (user == null) return NotFound("Usuario no encontrado.");

            if (user.UserStatusId == 2)
                return BadRequest("El usuario ya se encuentra ANULADO previamente.");

            // C. Obtener auditoría
            string currentUser = User.Identity?.Name ?? "Anonymous";

            // D. Cambiar estado a 2 (Inactivo) y registrar auditoría
            user.UserStatusId = 2;
            user.UserModify = currentUser;
            user.ModifyAt = DateTime.Now;

            // E. Guardar cambios
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuario anulado (inactivado) correctamente." });
        }

        // ==========================================
        // 5. PERMISOS
        // ==========================================
        [HttpGet("{id}/permissions")]
        public async Task<IActionResult> GetUserPermissionsIds(int id)
        {
            var exists = await _context.Users.AnyAsync(u => u.UserId == id);
            if (!exists) return NotFound("Usuario no encontrado");

            var rawPermissions = await _context.UsersModulesRoles
                .Where(umr => umr.UserId == id)
                .Select(umr => new
                {
                    umr.Id,
                    umr.ModuleId,
                    umr.RoleId
                })
                .ToListAsync();

            var modulesAccess = await _context.UsersModules
                .Where(um => um.UserId == id && um.StatusUsersModules == true)
                .Select(um => new
                {
                    um.Id,
                    um.ModuleId
                })
                .ToListAsync();

            return Ok(new
            {
                userId = id,
                rolesDetail = rawPermissions,
                modulesAccess = modulesAccess
            });
        }
    }
}