namespace SenaiHub.DTOs.Usuarios
{
    public class LerUsuarioDTO
    {
        public Guid UsuarioID { get; set; }
        public string NomeUsuario { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int? TipoUsuarioID { get; set; }
        public string NomeTipoUsuario { get; set; } = string.Empty;
    }
}
