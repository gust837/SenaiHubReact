namespace SenaiHub.DTOs.Usuarios
{
    public class CriarUsuarioDTO
    {
        public string NomeUsuario { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Senha { get; set; } = string.Empty;

        public int TipoUsuarioId { get; set; }
         
    }
}
