using MensageiroIF.Excecoes;
using System;
using System.Globalization;

namespace MensageiroIF.Dominio
{
    public class MensagemSistema : Mensagem
    {
        public int Prioridade { get; }

        public MensagemSistema(string remetente, string corpo, int prioridade) : base(remetente, Constantes.ChatGeral, DateTime.Now, corpo)
        {
            Prioridade = prioridade;
        }

        public override string Formatar()
        {
            return $"[{Data:dd/MM HH:mm}] [SISTEMA - prioridade {Prioridade}] {Remetente}: {Corpo}";
        }

        // Linha esperada: Tipo|Remetente|Corpo|Prioridade
        public static MensagemSistema CriarMensagem(string linha)
        {
            string[] campos = (linha ?? "").Split('|');
            if (campos.Length < 4)
                throw new ProtocoloInvalidoException($"Protocolo inválido! A linha possui {campos.Length} campos, mas são exigidos 4 [Tipo|Remetente|Corpo|Prioridade].");

            int prioridade;
            if (!int.TryParse(campos[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out prioridade))
                throw new ProtocoloInvalidoException("A prioridade precisa ser um número inteiro.");

            return new MensagemSistema(campos[1].Trim(), campos[2].Trim(), prioridade);
        }
    }
}
