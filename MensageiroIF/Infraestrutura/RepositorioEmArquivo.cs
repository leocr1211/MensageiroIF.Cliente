using MensageiroIF.Contratos;
using MensageiroIF.Dominio;
using MensageiroIF.Excecoes;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace MensageiroIF.Infraestrutura
{
    public class RepositorioEmArquivo : IRepositorioDeMensagens
    {
        private readonly CanalArquivo canal;
        private readonly AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();

        public RepositorioEmArquivo() : this(CaminhosPadrao.CaminhoHistorico) { }

        // Receber o caminho permite usar um arquivo temporário nos testes.
        public RepositorioEmArquivo(string caminho)
        {
            canal = new CanalArquivo(caminho);
        }

        public void Guardar(Mensagem mensagem)
        {
            string data = mensagem.Data.ToString(Constantes.FormatoData, CultureInfo.InvariantCulture);
            canal.Enviar($"ENVIAR|{mensagem.Remetente}|{mensagem.Destinatario}|{data}|{mensagem.Corpo}");
        }

        public List<Mensagem> Listar()
        {
            List<Mensagem> mensagens = new List<Mensagem>();
            foreach (string linha in canal.ReceberTodas())
            {
                if (string.IsNullOrWhiteSpace(linha)) continue;
                try
                {
                    mensagens.Add(analisador.Analisar(linha));
                }
                catch (ProtocoloInvalidoException ex)
                {
                    Debug.WriteLine("Linha ignorada: " + ex.Message);
                }
            }
            return mensagens;
        }
    }
}
