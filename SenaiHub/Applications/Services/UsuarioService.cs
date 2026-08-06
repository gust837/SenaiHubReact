using SenaiHub.Applications.Autenticacao;
using SenaiHub.Applications.Regras;
using SenaiHub.Domains;
using SenaiHub.DTOs.Usuarios;
using SenaiHub.Exceptions;
using SenaiHub.Interfaces;

namespace SenaiHub.Applications.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public List<LerUsuarioDTO> Listar()
        {
            List<Usuario> usuarios = _usuarioRepository.Listar();

            return usuarios.Select(usuario => ConverterParaDTO(usuario)).ToList();
        }

        public LerUsuarioDTO ObterPorId(Guid usuarioId)
        {
            Usuario usuario = _usuarioRepository.ObterPorId(usuarioId);

            if(usuario == null)
            {
                throw new Exception("Usuario nao encontrado.");
            }

            return ConverterParaDTO(usuario);
        }

        public void Adicionar(CriarUsuarioDTO dto)
        {
            ValidarDadosUsuario(dto);
            ValidarUsuarioDuplicado(dto);

            if (!_usuarioRepository.TipoUsuarioExiste(dto.TipoUsuarioId))
            {
                throw new DomainException("Tipo de usuario informado nao existe");
            }

            Usuario usuario = new Usuario
            {
                NomeUsuario = dto.NomeUsuario,
                Email = dto.Email,
                TipoUsuarioID = dto.TipoUsuarioId,
                Senha = CriptografarUsuario.CriptografarSenha(dto.Senha)
            };


            _usuarioRepository.Adicionar(usuario);
        }

        public void Atualizar(Guid usuarioId, CriarUsuarioDTO dto)
        {
            ValidarDadosUsuario(dto);

            Usuario usuarioBanco = _usuarioRepository.ObterPorId(usuarioId);

            if(usuarioBanco ==  null)
            {
                throw new DomainException("Usuario nao encontrado!");
            }

            ValidarUsuarioDuplicado(dto, usuarioId);

            if (!_usuarioRepository.TipoUsuarioExiste(dto.TipoUsuarioId))
            {
                throw new DomainException("Esse tipo de usuario nao existe!");
            }

            usuarioBanco.NomeUsuario = dto.NomeUsuario;
            usuarioBanco.Email = dto.Email;
            usuarioBanco.TipoUsuarioID = dto.TipoUsuarioId;

            _usuarioRepository.Atualizar(usuarioBanco);
        }

        private void ValidarDadosUsuario(CriarUsuarioDTO dto)
        {
            Validar.ValidarNome(dto.NomeUsuario);
            Validar.ValidarEmail(dto.Email);
        }

        private void ValidarUsuarioDuplicado(CriarUsuarioDTO dto, Guid? usuarioId = null)
        {
            Usuario usuarioDuplicado = _usuarioRepository.BuscarPorDuplicado(
                    dto.Email,
                    usuarioId
            );

            if (usuarioDuplicado == null)
            {
                return;
            }

            if(usuarioDuplicado.Email.ToLower() == dto.Email.ToLower())
            {
                throw new DomainException("Ja existe um outro usuario cadastrado com esse email.");
            }
        }

        private LerUsuarioDTO ConverterParaDTO(Usuario usuario)
        {
            return new LerUsuarioDTO
            {
                UsuarioID = usuario.UsuarioID,
                NomeUsuario = usuario.NomeUsuario,
                Email = usuario.Email,

                TipoUsuarioID = usuario.TipoUsuarioID,
                NomeTipoUsuario = usuario.TipoUsuario?.NomeTipo ?? string.Empty
            };
        }
    }
}
