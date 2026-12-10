using System;
using System.IO;

namespace MensageiroIF
{
    public static class CaminhosPadrao
    {
        // C:\ProgramData\MensageiroIF  (compartilhada entre usuários e sem exigir administrador)
        private static readonly string pastaRaiz = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MensageiroIF");

        public static readonly string CaminhoEventos = Path.Combine(pastaRaiz, "eventos.txt");
        public static readonly string CaminhoHistorico = Path.Combine(pastaRaiz, "historico.txt");
        public static readonly string CaminhoUsuarios = Path.Combine(pastaRaiz, "usuarios.txt");
    }
}
