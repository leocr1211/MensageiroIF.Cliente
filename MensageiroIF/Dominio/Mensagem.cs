using System;

namespace MensageiroIF.Dominio
{
    public abstract class Mensagem
    {
        public string Remetente { get; }
        public string Destinatario { get; }
        public DateTime Data { get; }
        public string Corpo { get; }

        protected Mensagem(string remetente, string destinatario, DateTime data, string corpo)
        {
            Remetente = remetente;
            Destinatario = destinatario;
            Data = data;
            Corpo = corpo;
        }

        // Cada tipo de mensagem decide como aparece na tela (polimorfismo).
        public abstract string Formatar();

        public override string ToString()
        {
            return Formatar();
        }
    }
}
