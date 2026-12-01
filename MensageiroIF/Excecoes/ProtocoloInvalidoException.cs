using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MensageiroIF.Excecoes
{
    public class ProtocoloInvalidoException : Exception
    {
        public ProtocoloInvalidoException(string mensagem) : base(mensagem) { }
    }
}
