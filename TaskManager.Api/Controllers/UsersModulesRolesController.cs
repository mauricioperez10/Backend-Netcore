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
    public class UsersModulesRolesController : ControllerBase
    {
        private readonly TaskManagerDbContext _context;

        public UsersModulesRolesController(TaskManagerDbContext context)
        {
            _context = context;
        }

        // Validación de seguridad idéntica (podría refactorizarse en un servicio común, 
        // pero lo dejo aquí para que el controlador sea independiente por el tiempo que se tiene).
        private async Task<bool> AdminHasPermission(string adminNameUser, int requiredRoleId)
        {
            var admin = await _context.Users.FirstOrDefaultAsync(u => u.NameUser == adminNameUser && u.UserStatusId == 1);
            if (admin == null) return false;

            // LINQ Join para asegurar que tenga el rol Y el módulo encendido
            return await (from umr in _context.UsersModulesRoles
                          join um in _context.UsersModules
                          on new { umr.UserId, umr.ModuleId } equals new { um.UserId, um.ModuleId }
                          where umr.UserId == admin.UserId
                             && umr.ModuleId == 1 // Módulo de Usuarios 
                             && umr.RoleId == requiredRoleId
                             && um.StatusUsersModules == true // <--- Validamos que este Activo
                          select umr.Id).AnyAsync();
        }

        // ==========================================
        // 1. VER ROLES DE UN USUARIO EN UN MÓDULO
        // ==========================================
        [HttpGet("{targetUserId}/{moduleId}")]
        public async Task<IActionResult> GetRolesByUserModule(int targetUserId, int moduleId)
        {
            string currentAdmin = User.Identity?.Name;
            if (!await AdminHasPermission(currentAdmin, 1)) // 1 = Ver
                return Unauthorized("No tienes permisos para ver roles.");

            var roles = await _context.UsersModulesRoles
                .Include(r => r.Role)
                .Where(umr => umr.UserId == targetUserId && umr.ModuleId == moduleId)
                .Select(umr => new
                {
                    umr.Id,
                    umr.RoleId,
                    RoleName = umr.Role.TitleRole,
                    AssignedBy = umr.UserLogin,
                    AssignedAt = umr.CreatedAt
                })
                .ToListAsync();

            return Ok(roles);
        }

        // ==========================================
        // 2. ASIGNAR ROL (CREAR)
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> AssignRole([FromBody] UserRoleAssignDto dto)
        {
            string currentAdmin = User.Identity?.Name;
            if (!await AdminHasPermission(currentAdmin, 2)) // 2 = Crear
                return Unauthorized("No tienes permisos para asignar roles.");

            // A. VALIDACIÓN VITAL: ¿Tiene el usuario el Módulo Activo?
            // No tiene sentido darle rol de "Eliminar" en "Usuarios" si no tiene acceso a "Usuarios".
            var hasModuleActive = await _context.UsersModules
                .AnyAsync(um => um.UserId == dto.TargetUserId
                             && um.ModuleId == dto.ModuleId
                             && um.StatusUsersModules == true);

            if (!hasModuleActive)
                return BadRequest("No puedes asignar un rol porque el usuario NO tiene este módulo activo o asignado.");

            // B. Validar Duplicados
            var exists = await _context.UsersModulesRoles
                .AnyAsync(umr => umr.UserId == dto.TargetUserId
                              && umr.ModuleId == dto.ModuleId
                              && umr.RoleId == dto.RoleId);

            if (exists) return BadRequest("El usuario ya tiene este rol asignado en este módulo.");

            // C. Crear
            var newRoleAssign = new UsersModulesRole
            {
                UserId = dto.TargetUserId,
                ModuleId = dto.ModuleId,
                RoleId = dto.RoleId,
                UserLogin = currentAdmin,
                CreatedAt = DateTime.Now
            };

            _context.UsersModulesRoles.Add(newRoleAssign);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Rol asignado correctamente." });
        }

        // ==========================================
        // 3. ELIMINAR ROL (DELETE FISICO)
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveRole(int id)
        {
            string currentAdmin = User.Identity?.Name;
            if (!await AdminHasPermission(currentAdmin, 4)) // 4 = Eliminar
                return Unauthorized("No tienes permisos para quitar roles.");

            var roleAssign = await _context.UsersModulesRoles.FindAsync(id);
            if (roleAssign == null) return NotFound("Asignación de rol no encontrada.");

            _context.UsersModulesRoles.Remove(roleAssign);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Rol eliminado correctamente." });
        }
    }
}