using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppMaui.Models
{
    internal class AuthResult
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public User? AuthenticatedUser { get; set; }
    }
}
