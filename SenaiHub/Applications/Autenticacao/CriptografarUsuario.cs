using System.Security.Cryptography;
using System.Text;

namespace SenaiHub.Applications.Autenticacao
{
    public class CriptografarUsuario
    {
        public static byte[] CriptografarSenha(string senha)
        {
            SHA256 sha256 = SHA256.Create();
            byte[] bytesSenha = Encoding.UTF8.GetBytes(senha);
            byte[] senhaCriptografada = sha256.ComputeHash(bytesSenha);

            return senhaCriptografada;
        }
    }
}
