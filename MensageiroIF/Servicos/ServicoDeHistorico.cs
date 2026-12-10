using MensageiroIF.Contratos;
using MensageiroIF.Dominio;
using MensageiroIF.Excecoes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MensageiroIF.Servicos
{
    public class ServicoDeHistorico
    {
        private readonly IRepositorioDeMensagens repo;

        public ServicoDeHistorico(IRepositorioDeMensagens repositorio)
        {
            repo = repositorio;
        }

        public int Contar()
        {
            return repo.Listar().Count;
        }

        public void Registrar(string texto, string remetente, string destinatario, DateTime data)
        {
            texto = (texto ?? "").Trim();
            if (texto == "")
                throw new MensagemInvalidaException("Digite uma mensagem.");
            if (texto.Length > Constantes.LimiteMensagem)
                throw new MensagemInvalidaException($"A mensagem passa de {Constantes.LimiteMensagem} caracteres.");
            if (string.IsNullOrWhiteSpace(remetente) || string.IsNullOrWhiteSpace(destinatario))
                throw new MensagemInvalidaException("Remetente e destinatário são obrigatórios.");

            repo.Guardar(new MensagemTexto(texto, remetente, destinatario, data));
        }

        // Chat Geral: tudo enviado para o chat geral.
        // Conversa privada: mensagens entre "eu" e "outro", nos dois sentidos.
        public List<Mensagem> ObterConversa(string eu, string outro)
        {
            return repo.Listar().Where(m =>
                outro == Constantes.ChatGeral
                    ? m.Destinatario == Constantes.ChatGeral
                    : (m.Remetente == eu && m.Destinatario == outro) ||
                      (m.Remetente == outro && m.Destinatario == eu)).ToList();
        }
    }
}
