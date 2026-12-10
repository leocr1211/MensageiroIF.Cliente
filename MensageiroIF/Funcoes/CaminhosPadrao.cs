using System;
using System.IO;
namespace MensageiroIF
{
    public static class CaminhosPadrao
    {
        private static readonly string pastaRaiz = @"C:\MensageiroIF";
        public static readonly string CaminhoEventos = Path.Combine(pastaRaiz, "eventos.txt");
        public static readonly string CaminhoHistorico = Path.Combine(pastaRaiz, "historico.txt");
        public static readonly string CaminhoUsuarios = Path.Combine(pastaRaiz, "usuarios.txt");
        public static void GarantirPastaRaiz()
        {
            if (!Directory.Exists(pastaRaiz))
            {
                Directory.CreateDirectory(pastaRaiz);
            }
        }
    }
}
