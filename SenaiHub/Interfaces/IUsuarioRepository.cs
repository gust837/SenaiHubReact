using SenaiHub.Domains;

namespace SenaiHub.Interfaces
{
    public interface IUsuarioRepository
    {
        List<Usuario> Listar();

        Usuario BuscarPorDuplicado(string email, Guid? usuarioId = null);

        Usuario? ObterPorId(Guid usuarioID);

        Usuario? ObterPorEmail(string email);

        bool TipoUsuarioExiste(int tipoUsuarioId);

        void Adicionar(Usuario usuario);

        void Atualizar(Usuario usuario);

        void Remover(Guid usuarioID);
    }
}
