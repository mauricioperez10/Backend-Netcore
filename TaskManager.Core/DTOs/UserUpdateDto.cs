using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Api.DTOs
{
    public class UserUpdateDto
    {
        public string NameUser { get; set; }
        public string Password { get; set; } // Opcional: Si viene vacío, no se cambia
        public string FirstNames { get; set; }
        public string LastNames { get; set; }
    }
}