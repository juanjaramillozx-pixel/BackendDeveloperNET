using Microsoft.AspNetCore.Identity;

namespace BackendDeveloperNET.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Campo adicional para el rol
        public string Role { get; set; }
    }
}
