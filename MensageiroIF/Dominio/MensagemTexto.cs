using System;

namespace MensageiroIF.Dominio
{
    public class MensagemTexto : Mensagem
    {
        public MensagemTexto(string texto, string remetente, string destinatario, DateTime data) : base(remetente, destinatario, data, texto)
        {
        }

        public override string Formatar()
        {
            return $"[{Data:dd/MM HH:mm}] {Remetente}: {Corpo}";
        }
    }
}
