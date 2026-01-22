using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

// --- REFERENCIAS A TUS PROYECTOS ---
using TaskManager.Infrastructure.Data;  // DbContext
using TaskManager.Core.Entities;        // Entities
using TaskManager.Core.DTOs;            // DTOs

// --- ALIAS CRÍTICO ---
using TaskEntity = TaskManager.Core.Entities.Task;

namespace TaskManager.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly TaskManagerDbContext _context;

        // CONSTANTES DE ESTADO
        private const int STATUS_INGRESADA = 1; // 'Creada'
        private const int STATUS_ANULADA = 2;   // 'Anulada'
        private const int STATUS_COMPLETADA = 3; // 'Completada'

        // CONSTANTES DE SEGURIDAD
        private const int MODULE_ID = 2; // ID del módulo de Tareas en base de datos

        public TasksController(TaskManagerDbContext context)
        {
            _context = context;
        }

        // =========================================================================
        // 1. OBTENER TAREAS (GET)
        // =========================================================================
        [HttpGet("ObtenerTareas")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pagina = 1,
            [FromQuery] int cantidad = 10,
            [FromQuery] bool? completadas = null)
        {
            // Validar Permiso REAL contra base de datos
            if (!await ValidarPermiso(MODULE_ID, "VER"))
                return Unauthorized("No tiene permisos para ver tareas.");

            var query = _context.Tasks.AsQueryable();

            // Filtros
            if (completadas.HasValue)
            {
                if (completadas.Value)
                    query = query.Where(t => t.StatusTaskId == STATUS_COMPLETADA);
                else
                    query = query.Where(t => t.StatusTaskId == STATUS_INGRESADA);
            }
            else
            {
                query = query.Where(t => t.StatusTaskId != STATUS_ANULADA);
            }

            var total = await query.CountAsync();

            var data = await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((pagina - 1) * cantidad)
                .Take(cantidad)
                .Select(t => new
                {
                    t.TaskId,
                    t.Title,
                    t.StatusTaskId,
                    IsCompleted = t.StatusTaskId == STATUS_COMPLETADA,
                    t.CreatedAt,
                    t.UserLogin,
                    EstadoDescripcion = t.StatusTaskId == STATUS_INGRESADA ? "Ingresada" :
                                        t.StatusTaskId == STATUS_COMPLETADA ? "Completada" : "Anulada"
                })
                .ToListAsync();

            return Ok(new { Total = total, Pagina = pagina, Data = data });
        }

        // =========================================================================
        // 2. CREAR TAREA (POST)
        // =========================================================================
        [HttpPost("CrearTarea")]
        public async Task<IActionResult> Create([FromBody] TaskCreateDto model)
        {
            if (!await ValidarPermiso(MODULE_ID, "CREAR"))
                return Unauthorized("No tiene permisos para crear tareas.");

            // Validar unicidad
            bool existe = await _context.Tasks
                .AnyAsync(t => t.Title == model.Title && t.StatusTaskId != STATUS_ANULADA);

            if (existe) return BadRequest("Ya existe una tarea activa con este Título.");

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    string usuarioActual = ObtenerUsuarioActual();

                    // 1. Crear Tarea
                    var nuevaTarea = new TaskEntity
                    {
                        Title = model.Title,
                        StatusTaskId = STATUS_INGRESADA,
                        CreatedAt = DateTime.Now,
                        UserLogin = usuarioActual
                    };

                    _context.Tasks.Add(nuevaTarea);
                    await _context.SaveChangesAsync();

                    // 2. Crear Detalle
                    var detalle = new TasksDetail
                    {
                        TaskId = nuevaTarea.TaskId,
                        StatusTaskId = STATUS_INGRESADA,
                        CreatedAt = DateTime.Now,
                        UserLogin = usuarioActual
                    };

                    _context.TasksDetails.Add(detalle);
                    await _context.SaveChangesAsync();

                    transaction.Commit();
                    return Ok(new { Mensaje = "Tarea creada", Id = nuevaTarea.TaskId });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return StatusCode(500, $"Error interno: {ex.Message}");
                }
            }
        }

        // =========================================================================
        // 3. MODIFICAR TAREA (PUT)
        // =========================================================================
        [HttpPut("ModificarTarea/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TaskUpdateDto model)
        {
            if (!await ValidarPermiso(MODULE_ID, "Editar"))
                return Unauthorized("No tiene permisos para modificar tareas.");

            var tarea = await _context.Tasks.FindAsync(id);
            if (tarea == null) return NotFound("Tarea no encontrada.");

            if (tarea.StatusTaskId == STATUS_ANULADA)
                return BadRequest("No se puede editar una tarea anulada.");

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    string usuarioActual = ObtenerUsuarioActual();

                    // 1. Actualizar
                    tarea.Title = model.Title;
                    tarea.ModifyAt = DateTime.Now;
                    tarea.UserModify = usuarioActual;

                    _context.Tasks.Update(tarea);
                    await _context.SaveChangesAsync();

                    // 2. Historial
                    var detalle = new TasksDetail
                    {
                        TaskId = tarea.TaskId,
                        StatusTaskId = tarea.StatusTaskId,
                        CreatedAt = DateTime.Now,
                        UserLogin = usuarioActual
                    };

                    _context.TasksDetails.Add(detalle);
                    await _context.SaveChangesAsync();

                    transaction.Commit();
                    return Ok("Tarea modificada correctamente.");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return StatusCode(500, ex.Message);
                }
            }
        }

        // =========================================================================
        // 4. ELIMINAR TAREA (DELETE)
        // =========================================================================
        [HttpDelete("EliminarTarea/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await ValidarPermiso(MODULE_ID, "Eliminar"))
                return Unauthorized("No tiene permisos para eliminar tareas.");

            var tarea = await _context.Tasks.FindAsync(id);
            if (tarea == null) return NotFound();

            if (tarea.StatusTaskId == STATUS_ANULADA) return BadRequest("La tarea ya está anulada.");

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    string usuarioActual = ObtenerUsuarioActual();

                    // 1. Anular
                    tarea.StatusTaskId = STATUS_ANULADA;
                    tarea.ModifyAt = DateTime.Now;
                    tarea.UserModify = usuarioActual;

                    _context.Tasks.Update(tarea);
                    await _context.SaveChangesAsync();

                    // 2. Historial
                    var detalle = new TasksDetail
                    {
                        TaskId = tarea.TaskId,
                        StatusTaskId = STATUS_ANULADA,
                        CreatedAt = DateTime.Now,
                        UserLogin = usuarioActual
                    };

                    _context.TasksDetails.Add(detalle);
                    await _context.SaveChangesAsync();

                    transaction.Commit();
                    return Ok("Tarea anulada correctamente.");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return StatusCode(500, ex.Message);
                }
            }
        }

        // =========================================================================
        // 5. VER HISTORIAL (GET)
        // =========================================================================
        [HttpGet("HistorialTarea/{id}")]
        public async Task<IActionResult> GetHistory(int id)
        {
            if (!await ValidarPermiso(MODULE_ID, "VER"))
                return Unauthorized("No tiene permisos para ver historial.");

            var historial = await _context.TasksDetails
                .Where(d => d.TaskId == id)
                .Include(d => d.StatusTask)
                .OrderByDescending(d => d.CreatedAt)
                .Select(d => new
                {
                    d.DetailTaskId,
                    d.StatusTaskId,
                    NombreEstado = d.StatusTask != null ? d.StatusTask.TitleTask : "Desconocido",
                    d.CreatedAt,
                    d.UserLogin
                })
                .ToListAsync();

            return Ok(historial);
        }

        // =========================================================================
        // 6. COMPLETAR TAREA (PATCH)
        // =========================================================================
        [HttpPatch("CompletarTarea/{id}")]
        public async Task<IActionResult> Complete(int id)
        {
            // Usamos el permiso "Editar" para completar tareas
            if (!await ValidarPermiso(MODULE_ID, "Editar"))
                return Unauthorized("No tiene permisos para completar tareas.");

            var tarea = await _context.Tasks.FindAsync(id);
            if (tarea == null) return NotFound("Tarea no encontrada.");

            if (tarea.StatusTaskId == STATUS_ANULADA)
                return BadRequest("No se puede completar una tarea que está anulada.");

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    string usuarioActual = ObtenerUsuarioActual();

                    // 1. Actualizar Tarea a estado 3
                    tarea.StatusTaskId = STATUS_COMPLETADA;
                    tarea.ModifyAt = DateTime.Now;
                    tarea.UserModify = usuarioActual;

                    _context.Tasks.Update(tarea);
                    await _context.SaveChangesAsync();

                    // 2. Registrar en Historial (TasksDetail)
                    var detalle = new TasksDetail
                    {
                        TaskId = tarea.TaskId,
                        StatusTaskId = STATUS_COMPLETADA,
                        CreatedAt = DateTime.Now,
                        UserLogin = usuarioActual
                    };

                    _context.TasksDetails.Add(detalle);
                    await _context.SaveChangesAsync();

                    transaction.Commit();
                    return Ok(new { Mensaje = "Tarea finalizada con éxito." });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return StatusCode(500, $"Error interno: {ex.Message}");
                }
            }
        }

        // =========================================================================f
        // MÉTODOS AUXILIARES REALES
        // =========================================================================

        private string ObtenerUsuarioActual()
        {
            // Obtiene el UserLogin del token (Claim Types.Name)
            return User.Identity?.Name ?? "UNKNOWN";
        }


        /// Valida si el usuario logueado tiene el Rol especificado para el Módulo especificado.
        /// Consulta la tabla UsersModulesRoles.
        private async Task<bool> ValidarPermiso(int moduleId, string nombreRolRequerido)
        {
            var userLogin = ObtenerUsuarioActual();

            if (string.IsNullOrEmpty(userLogin) || userLogin == "UNKNOWN")
                return false;

            // CORRECCIÓN: Ahora hacemos un JOIN (cruce) entre Roles y Módulos.
            // Validamos que tenga el ROL asignado Y ADEMÁS que el MÓDULO esté ACTIVO (true).
            var tienePermiso = await (from umr in _context.UsersModulesRoles
                                      join um in _context.UsersModules
                                      on new { umr.UserId, umr.ModuleId } equals new { um.UserId, um.ModuleId }
                                      where umr.User.NameUser == userLogin
                                         && umr.ModuleId == moduleId
                                         && umr.Role.TitleRole == nombreRolRequerido
                                         && um.StatusUsersModules == true // <--- ESTO FALTABA (Validar activo)
                                      select umr.Id).AnyAsync();

            return tienePermiso;
        }
    }
}