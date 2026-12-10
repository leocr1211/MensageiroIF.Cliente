using MensageiroIF.Infraestrutura;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace MensageiroIF.Funcoes
{
    public static class FuncoesEventos
    {
        private static readonly CanalArquivo canal = new CanalArquivo(CaminhosPadrao.CaminhoEventos);

        private static string Agora()
        {
            return DateTime.Now.ToString(Constantes.FormatoData, CultureInfo.InvariantCulture);
        }

        private static string Limpar(string texto)
        {
            return (texto ?? "").Replace("|", " ").Replace("\r", " ").Replace("\n", " ");
        }

        private static void Registrar(string linha)
        {
            try
            {
                canal.Enviar(linha);
            }
            catch (IOException ex)
            {
                // Falha ao registrar o log não pode derrubar o app.
                Debug.WriteLine("Não foi possível registrar o evento: " + ex.Message);
            }
        }

        public static void RegistrarEntrada(string usuario)
        {
            Registrar($"ENTROU|{Limpar(usuario)}|{Agora()}");
        }

        public static void RegistrarSaida(string usuario)
        {
            Registrar($"SAIU|{Limpar(usuario)}|{Agora()}");
        }

        public static void RegistrarCadastro(string usuario)
        {
            Registrar($"CADASTRO|{Limpar(usuario)}|{Agora()}");
        }

        public static void RegistrarEnvio(string remetente, string destinatario, string mensagem)
        {
            Registrar($"ENVIOU|{Limpar(remetente)}|{Limpar(destinatario)}|{Agora()}|{Limpar(mensagem)}");
        }

        public static List<string> ObterEventos()
        {
            return canal.ReceberTodas();
        }
    }
}
