using Microsoft.EntityFrameworkCore;
using SenaiHub.Contexts;
using SenaiHub.Domains;
using SenaiHub.Interfaces;

namespace SenaiHub.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly SenaiHubContext _context;

        public UsuarioRepository(SenaiHubContext context)
        {
            _context = context;
        }

        public List<Usuario> Listar()
        {
            return _context.Usuario.ToList();
        }

        public Usuario? ObterPorId(Guid usuarioID)
        {
            return _context.Usuario.Find(usuarioID);
        }

        public Usuario BuscarPorDuplicado(string email, Guid? usuarioId = null)
        {
            var consulta = _context.Usuario.AsQueryable();

            if (usuarioId.HasValue)
            {
                consulta = consulta.Where(usuario => usuario.UsuarioID != usuarioId.Value);
            }

            return consulta.FirstOrDefault(usuario =>
                usuario.Email.ToLower() == email.ToLower()
            );
        }

        public bool TipoUsuarioExiste(int tipoUsuarioId)
        {
            return _context.TipoUsuario.Any(tipoUsuario => tipoUsuario.TipoUsuarioID == tipoUsuarioId);
        }

        public Usuario? ObterPorEmail(string email)
        {
            return _context.Usuario.FirstOrDefault(usuario => usuario.Email == email);
        }


        public void Adicionar(Usuario usuario)
        {
            _context.Usuario.Add(usuario);
            _context.SaveChanges();
        }


        public void Atualizar(Usuario usuario)
        {
            Usuario? usuarioBanco = _context.Usuario.FirstOrDefault(u => u.UsuarioID == usuario.UsuarioID);

            if (usuarioBanco == null)
            {
                return;
            }

            usuarioBanco.NomeUsuario = usuario.NomeUsuario;
            usuarioBanco.Email = usuario.Email;
            usuarioBanco.Senha = usuario.Senha;

            _context.SaveChanges();
        }

        public void Remover(Guid id)
        {
            Usuario? usuarioBanco = _context.Usuario.FirstOrDefault(u => u.UsuarioID == id);

            if (usuarioBanco == null)
            {
                return;
            }
            _context.Usuario.Remove(usuarioBanco);
            _context.SaveChanges();
        }
    }
}
