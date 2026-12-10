using MensageiroIF.Excecoes;
using MensageiroIF.Servidor;
using System;
using System.IO;
using System.Threading;
namespace MensageiroIF.Servicos
{
    public static class MonitorEventos
    {
        public static void Iniciar()
        {
            CaminhosPadrao.GarantirPastaRaiz();
            Console.WriteLine("Servidor iniciado!");
            Console.WriteLine("Monitorando eventos...\n");
            int ultimaLinha = 0;
            while (true)
            {
                try
                {
                    if (File.Exists(CaminhosPadrao.CaminhoEventos))
                    {
                        string[] linhas = File.ReadAllLines(CaminhosPadrao.CaminhoEventos);

                        while (ultimaLinha < linhas.Length)
                        {
                            ProcessadorEventos.Processar(linhas[ultimaLinha]);
                            ultimaLinha++;
                        }
                    }
                }
                catch (ProtocoloInvalidoException ex)
                {
                    Console.WriteLine("Erro ao processar evento: " + ex.Message);
                }
                Thread.Sleep(500);
            }
        }
    }
}
