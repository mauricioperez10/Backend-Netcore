using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.DTOs;
using TaskManager.Infrastructure.Data;
using TaskManager.Core.Entities;

namespace TaskManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersModulesController : ControllerBase
    {
        private readonly TaskManagerDbContext _context;

        public UsersModulesController(TaskManagerDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // MÉTODO PRIVADO DE SEGURIDAD (REUTILIZABLE)
        // ==========================================
        private async Task<bool> AdminHasPermission(string adminNameUser, int requiredRoleId)
        {
            // 1. Buscamos al admin activo
            var admin = await _context.Users.FirstOrDefaultAsync(u => u.NameUser == adminNameUser && u.UserStatusId == 1);
            if (admin == null) return false;

            // 2. Validamos Rol Y Estado del Módulo
            var hasPermission = await (from umr in _context.UsersModulesRoles
                                       join um in _context.UsersModules
                                       on new { umr.UserId, umr.ModuleId } equals new { um.UserId, um.ModuleId }
                                       where umr.UserId == admin.UserId
                                          && umr.ModuleId == 1 // Módulo de Usuarios
                                          && umr.RoleId == requiredRoleId
                                          && um.StatusUsersModules == true // <--- Validamos que esté ACTIVO
                                       select umr.Id).AnyAsync();

            return hasPermission;
        }

        // ==========================================
        // 1. VER MÓDULOS DE UN USUARIO (GET)
        // ==========================================
        [HttpGet("{targetUserId}")]
        public async Task<IActionResult> GetModulesByUser(int targetUserId)
        {
            // A. VALIDAR PERMISOS DEL ADMIN (Requiere Rol 1 = Ver)
            string currentAdmin = User.Identity?.Name;
            if (!await AdminHasPermission(currentAdmin, 1))
                return Unauthorized("No tienes permisos de 'Ver' en el módulo de Usuarios.");

            // B. Obtener los módulos asignados con JOIN
            var modules = await _context.UsersModules
                .Include(um => um.Module) // Join para traer el nombre
                .Where(um => um.UserId == targetUserId && um.StatusUsersModules == true)
                .Select(um => new
                {
                    um.Id, // ID de la asignación
                    um.ModuleId,
                    ModuleName = um.Module.TitleModule,
                    AssignedAt = um.CreatedAt,
                    AssignedBy = um.UserLogin
                })
                .ToListAsync();

            return Ok(modules);
        }

        // ==========================================
        // 2. ASIGNAR MÓDULO (CREAR)
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> AssignModule([FromBody] UserModuleAssignDto dto)
        {
            // A. VALIDAR PERMISOS DEL ADMIN (Requiere Rol 2 = Crear)
            string currentAdmin = User.Identity?.Name;
            if (!await AdminHasPermission(currentAdmin, 2))
                return Unauthorized("No tienes permisos de 'Crear' en el módulo de Usuarios.");

            // B. Validar si ya existe la asignación
            var existing = await _context.UsersModules
                .FirstOrDefaultAsync(um => um.UserId == dto.TargetUserId && um.ModuleId == dto.ModuleId);

            if (existing != null)
            {
                if (existing.StatusUsersModules == true)
                    return BadRequest("El usuario ya tiene este módulo activo.");

                // Si existe pero estaba inactivo (false), lo reactivamos
                existing.StatusUsersModules = true;
                existing.UserModify = currentAdmin;
                existing.ModifyAt = DateTime.Now;
                _context.UsersModules.Update(existing);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Módulo reactivado correctamente." });
            }

            // C. Crear nueva asignación
            var newAssignment = new UsersModule
            {
                UserId = dto.TargetUserId,
                ModuleId = dto.ModuleId,
                StatusUsersModules = true,
                UserLogin = currentAdmin,
                CreatedAt = DateTime.Now
            };

            _context.UsersModules.Add(newAssignment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Módulo asignado correctamente." });
        }

        // ==========================================
        // 3. ANULAR MÓDULO (ELIMINAR Lógico)
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveModule(int id)
        {
            // A. VALIDAR PERMISOS DEL ADMIN (Requiere Rol 4 = Eliminar)
            string currentAdmin = User.Identity?.Name;
            if (!await AdminHasPermission(currentAdmin, 4))
                return Unauthorized("No tienes permisos de 'Eliminar/Anular' en el módulo de Usuarios.");

            // B. Buscar la asignación
            var assignment = await _context.UsersModules.FindAsync(id);
            if (assignment == null) return NotFound("Asignación no encontrada.");

            if (assignment.StatusUsersModules == false)
                return BadRequest("El módulo ya se encuentra anulado.");

            // C. Anular (Soft Delete)
            assignment.StatusUsersModules = false;
            assignment.UserModify = currentAdmin;
            assignment.ModifyAt = DateTime.Now;

            _context.UsersModules.Update(assignment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Módulo anulado (inactivado) correctamente." });
        }
    }
}