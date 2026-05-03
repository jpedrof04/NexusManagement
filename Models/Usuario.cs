using Microsoft.AspNetCore.Identity;

namespace nexwebapp.Models
{
    public class Usuario : IdentityUser
    {
        public string Level { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Nivel { get; set; } = string.Empty;
    }
}
