using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Api.DTOs
{
    public class UserModuleAssignDto
    {
        public int TargetUserId { get; set; } // A quién se le asigna
        public int ModuleId { get; set; }     // Qué módulo
    }

    public class UserRoleAssignDto
    {
        public int TargetUserId { get; set; }
        public int ModuleId { get; set; }
        public int RoleId { get; set; }
    }
}
