using System;

namespace MensageiroIF.Excecoes
{
    /// <summary>
    /// Exceção lançada quando o login de usuário falha.
    /// </summary>
    public class LoginInvalidoException : Exception
    {
        public LoginInvalidoException(string mensagem) : base(mensagem) { }
    }
}
