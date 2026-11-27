namespace CordilleraAutomotriz.Models
{
    public class AdminUserViewModel
    {
        public string Id { get; set; } = "";
        public string NombreCompleto { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Rol { get; set; } = "";
        public bool Deshabilitada { get; set; }
    }
}