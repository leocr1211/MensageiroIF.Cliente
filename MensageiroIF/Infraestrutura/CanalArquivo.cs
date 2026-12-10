using MensageiroIF.Contratos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace MensageiroIF.Infraestrutura
{
    class CanalArquivo : ICanalDeComunicacao
    {
        private readonly string caminho;
        public CanalArquivo(string caminhoArquivo)
        {
            caminho = caminhoArquivo;
            CaminhosPadrao.GarantirPastaRaiz();

            if (!File.Exists(caminho))
            {
                File.WriteAllText(caminho, string.Empty);
            }
        }
        public void Enviar(string linha)
        {
            File.AppendAllText(caminho, linha + Environment.NewLine);
        }
        public List<string> ReceberTodas()
        {
            if (!File.Exists(caminho))
            {
                return new List<string>();
            }
            try
            {
                using (FileStream stream = new FileStream(caminho, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (StreamReader reader = new StreamReader(stream))
                {
                    List<string> linhas = new List<string>();
                    string linha;
                    while ((linha = reader.ReadLine()) != null)
                    {
                        linhas.Add(linha);
                    }
                    return linhas;
                }
            }
            catch (IOException)
            {
                // Se não conseguir ler agora, retorna lista vazia e tenta depois
                return new List<string>();
            }
        }
    }
}