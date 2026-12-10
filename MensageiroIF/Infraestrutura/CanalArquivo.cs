using MensageiroIF.Contratos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace MensageiroIF.Infraestrutura
{
    /// <summary>
    /// Único lugar do projeto que lê/escreve linhas em arquivo.
    /// Tenta algumas vezes quando outro processo está usando o arquivo.
    /// </summary>
    public class CanalArquivo : ICanalDeComunicacao
    {
        private const int Tentativas = 5;
        private readonly string caminho;

        public CanalArquivo(string caminhoArquivo)
        {
            caminho = caminhoArquivo;
            Directory.CreateDirectory(Path.GetDirectoryName(caminho));
            // AppendAllText cria o arquivo se não existir e nunca apaga o conteúdo.
            Tentar(() => File.AppendAllText(caminho, string.Empty));
        }

        public void Enviar(string linha)
        {
            // Quebra de linha dentro da mensagem quebraria o formato do arquivo.
            linha = (linha ?? "").Replace("\r", " ").Replace("\n", " ");
            Tentar(() => File.AppendAllText(caminho, linha + Environment.NewLine));
        }

        public List<string> ReceberTodas()
        {
            List<string> linhas = new List<string>();
            Tentar(() =>
            {
                linhas.Clear();
                using (FileStream stream = new FileStream(caminho, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (StreamReader leitor = new StreamReader(stream))
                {
                    string linha;
                    while ((linha = leitor.ReadLine()) != null)
                        linhas.Add(linha);
                }
            });
            return linhas;
        }

        private static void Tentar(Action acao)
        {
            for (int i = 1; ; i++)
            {
                try
                {
                    acao();
                    return;
                }
                catch (IOException) when (i < Tentativas)
                {
                    Thread.Sleep(50);
                }
            }
        }
    }
}
