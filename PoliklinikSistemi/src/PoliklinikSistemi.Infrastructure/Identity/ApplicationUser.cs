using Microsoft.AspNetCore.Identity;

namespace PoliklinikSistemi.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Rol { get; set; } = "Hasta"; // Hasta, Doktor, Admin
}
