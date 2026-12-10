using MensageiroIF.Cliente.Apresentação;
using MensageiroIF.Infraestrutura;
using MensageiroIF.Servicos;
using System;
using System.Windows.Forms;

namespace MensageiroIF.Cliente
{
    internal static class Program
    {
        // Serviço único do aplicativo, criado aqui e repassado para as telas.
        internal static ServicoDeHistorico Servico;

        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Servico = new ServicoDeHistorico(new RepositorioEmArquivo());
                Application.Run(new FormCadastro());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
