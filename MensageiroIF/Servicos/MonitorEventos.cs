using MensageiroIF.Infraestrutura;
using System;
using System.Threading;

namespace MensageiroIF.Servicos
{
    public static class MonitorEventos
    {
        public static void Iniciar()
        {
            CanalArquivo canal = new CanalArquivo(CaminhosPadrao.CaminhoEventos);
            Console.WriteLine("Servidor iniciado!");
            Console.WriteLine("Monitorando eventos...\n");

            // Começa do fim: eventos antigos não são repetidos quando o servidor reinicia.
            int ultimaLinha = 0;
            try { ultimaLinha = canal.ReceberTodas().Count; }
            catch (Exception ex) { Console.WriteLine("Erro ao ler eventos: " + ex.Message); }

            while (true)
            {
                try
                {
                    var linhas = canal.ReceberTodas();
                    if (ultimaLinha > linhas.Count)
                        ultimaLinha = 0; // arquivo foi apagado/recriado

                    for (; ultimaLinha < linhas.Count; ultimaLinha++)
                        ProcessadorEventos.Processar(linhas[ultimaLinha]);
                }
                catch (Exception ex)
                {
                    // O servidor nunca pode cair por causa de um erro de leitura.
                    Console.WriteLine("Erro ao processar evento: " + ex.Message);
                }
                Thread.Sleep(500);
            }
        }
    }
}
