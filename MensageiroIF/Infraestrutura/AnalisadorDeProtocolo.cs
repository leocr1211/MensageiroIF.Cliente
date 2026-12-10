using MensageiroIF.Dominio;
using MensageiroIF.Excecoes;
using System;
using System.Globalization;
using System.Linq;

namespace MensageiroIF.Infraestrutura
{
    public class AnalisadorDeProtocolo
    {
        // Formato: ENVIAR|remetente|destinatario|data|conteudo (o conteúdo pode ter '|')
        public MensagemTexto Analisar(string linha)
        {
            if (string.IsNullOrWhiteSpace(linha))
                throw new ProtocoloInvalidoException("O protocolo não pode estar vazio.");

            string[] campos = linha.Split('|');
            if (campos.Length < 5)
                throw new ProtocoloInvalidoException("O protocolo possui campos insuficientes.");

            if (campos[0].Trim() != "ENVIAR")
                throw new ProtocoloInvalidoException("Comando inválido. Esperado: ENVIAR.");

            string remetente = campos[1].Trim();
            if (remetente == "")
                throw new ProtocoloInvalidoException("O remetente não pode estar vazio.");

            string destinatario = campos[2].Trim();
            if (destinatario == "")
                throw new ProtocoloInvalidoException("O destinatário não pode estar vazio.");

            DateTime data;
            if (!DateTime.TryParse(campos[3].Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out data))
                throw new ProtocoloInvalidoException("A data informada é inválida.");

            string conteudo = string.Join("|", campos.Skip(4));
            if (string.IsNullOrWhiteSpace(conteudo))
                throw new ProtocoloInvalidoException("O conteúdo da mensagem não pode estar vazio.");

            return new MensagemTexto(conteudo, remetente, destinatario, data);
        }
    }
}
