using System;

namespace MensageiroIF.Excecoes
{
    public class MensagemInvalidaException : Exception
    {
        public MensagemInvalidaException(string mensagem) : base(mensagem) { }
    }
}
