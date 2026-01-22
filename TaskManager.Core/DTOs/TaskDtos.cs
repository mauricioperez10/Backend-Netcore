using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;

namespace TaskManager.Core.DTOs
{
    // DTO para Crear Tarea
    public class TaskCreateDto
    {
        [Required(ErrorMessage = "El título es obligatorio")]
        [MaxLength(150, ErrorMessage = "El título no puede exceder 150 caracteres")]
        public string Title { get; set; }
    }

    // DTO para Modificar Tarea
    public class TaskUpdateDto
    {
        [Required(ErrorMessage = "El título es obligatorio")]
        [MaxLength(150, ErrorMessage = "El título no puede exceder 150 caracteres")]
        public string Title { get; set; }
    }
}