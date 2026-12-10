using MensageiroIF.Contratos;
using MensageiroIF.Dominio;
using MensageiroIF.Excecoes;
using MensageiroIF.Infraestrutura;
using MensageiroIF.Servicos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MensageiroIF.Infraestrutura
{
    public class RepositorioEmArquivo : IRepositorioDeMensagens
    {
        private readonly CanalArquivo canal;
        public RepositorioEmArquivo()
        {
            CaminhosPadrao.GarantirPastaRaiz();
            canal = new CanalArquivo(CaminhosPadrao.CaminhoHistorico);
        }
        public void Guardar(Mensagem mensagem)
        {
            string linha = $"ENVIAR|{mensagem.Remetente}|{mensagem.Destinatario}|{mensagem.Data:yyyy-MM-ddTHH:mm:ss}|{mensagem.Corpo}";
            canal.Enviar(linha);
        }
        public List<Mensagem> Listar()
        {
            List<Mensagem> mensagens = new List<Mensagem>();
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            foreach (string linha in canal.ReceberTodas())
            {
                if (string.IsNullOrWhiteSpace(linha)) continue;
                try
                {
                    mensagens.Add(analisador.Analisar(linha));
                }
                catch(ProtocoloInvalidoException ex)
                {
                    Console.WriteLine("Erro ao analisar linha: " + ex.Message);
                }
            }
            return mensagens;
        }
    }
}
