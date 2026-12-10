using MensageiroIF.Excecoes;
using MensageiroIF.Infraestrutura;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace MensageiroIF.Funcoes
{
    public static class FuncoesUsuario
    {
        // Arquivo usuarios.txt: uma linha por usuário no formato  nome|hashDaSenha
        private static readonly CanalArquivo canal = new CanalArquivo(CaminhosPadrao.CaminhoUsuarios);

        // A senha nunca é gravada: só o hash (PBKDF2). O resultado em Base64 não contém '|'.
        private static string Hash(string nome, string senha)
        {
            byte[] sal = Encoding.UTF8.GetBytes("MensageiroIF|" + nome.ToLowerInvariant());
            using (Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(senha, sal, 10000))
                return Convert.ToBase64String(kdf.GetBytes(32));
        }

        private static List<string[]> LerUsuarios()
        {
            return canal.ReceberTodas()
                        .Select(linha => linha.Split('|'))
                        .Where(dados => dados.Length == 2)
                        .ToList();
        }

        public static void Cadastrar(string nome, string senha)
        {
            nome = (nome ?? "").Trim();
            if (nome == "" || string.IsNullOrEmpty(senha))
                throw new CadastroInvalidoException("Preencha todos os campos.");
            if (nome.IndexOfAny(new[] { '|', '\r', '\n' }) >= 0)
                throw new CadastroInvalidoException("O nome não pode ter o caractere | nem quebra de linha.");
            if (nome.Equals(Constantes.ChatGeral, StringComparison.OrdinalIgnoreCase))
                throw new CadastroInvalidoException("Esse nome é reservado.");
            if (Existe(nome))
                throw new CadastroInvalidoException("Usuário já cadastrado.");

            canal.Enviar(nome + "|" + Hash(nome, senha));
        }

        // Devolve o nome exatamente como foi cadastrado, ou null se o login estiver errado.
        public static string Autenticar(string nome, string senha)
        {
            nome = (nome ?? "").Trim();
            if (nome == "" || string.IsNullOrEmpty(senha))
                return null;

            string hash = Hash(nome, senha);
            string[] achado = LerUsuarios().FirstOrDefault(d => d[0].Equals(nome, StringComparison.OrdinalIgnoreCase) && d[1] == hash);

            return achado == null ? null : achado[0];
        }

        public static bool Existe(string nome)
        {
            return ObterUsuarios().Contains(nome, StringComparer.OrdinalIgnoreCase);
        }

        public static List<string> ObterUsuarios()
        {
            return LerUsuarios().Select(d => d[0]).Distinct().ToList();
        }
    }
}
