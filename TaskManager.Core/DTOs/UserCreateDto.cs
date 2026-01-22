using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Api.DTOs
{
    public class UserCreateDto
    {
        public string NameUser { get; set; }
        public string Password { get; set; }
        public string FirstNames { get; set; }
        public string LastNames { get; set; }
    }
}
