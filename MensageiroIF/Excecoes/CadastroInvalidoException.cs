using System;

namespace MensageiroIF.Excecoes
{
    /// <summary>
    /// Exceção lançada quando o cadastro de usuário é inválido.
    /// </summary>
    public class CadastroInvalidoException : Exception
    {
        public CadastroInvalidoException(string mensagem) : base(mensagem) { }
    }
}
