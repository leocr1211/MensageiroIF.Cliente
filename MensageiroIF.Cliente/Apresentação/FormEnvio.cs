using MensageiroIF.Dominio;
using MensageiroIF.Excecoes;
using MensageiroIF.Funcoes;
using MensageiroIF.Servicos;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MensageiroIF.Cliente.Apresentação
{
    public partial class FormEnvio : Form
    {
        private readonly ServicoDeHistorico servico;
        private readonly Usuario usuarioAtual;
        private readonly Timer temporizador = new Timer();
        private int quantidadeMensagens;
        private bool carregandoDestinatarios;

        public FormEnvio(ServicoDeHistorico servico, Usuario usuarioAtual)
        {
            InitializeComponent();
            this.servico = servico;
            this.usuarioAtual = usuarioAtual;

            temporizador.Interval = 1000;
            temporizador.Tick += Temporizador_Tick;
            FormClosed += FormEnvio_FormClosed;
        }

        private void FormEnvio_Load(object sender, EventArgs e)
        {
            CarregarDestinatarios();
            AtualizarHistorico();
            temporizador.Start();
        }

        // Devolve true se a lista de destinatários mudou.
        private bool CarregarDestinatarios()
        {
            string selecionado = cmbDestinatario.SelectedItem != null
                ? cmbDestinatario.SelectedItem.ToString()
                : Constantes.ChatGeral;

            List<string> novos = FuncoesUsuario.ObterUsuarios();
            novos.RemoveAll(u => u.Equals(usuarioAtual.Apelido, StringComparison.OrdinalIgnoreCase));
            novos.Insert(0, Constantes.ChatGeral);

            List<string> atuais = cmbDestinatario.Items.Cast<object>().Select(i => i.ToString()).ToList();
            if (novos.SequenceEqual(atuais))
                return false;

            carregandoDestinatarios = true; // evita recarregar o histórico a cada item
            cmbDestinatario.BeginUpdate();
            try
            {
                cmbDestinatario.Items.Clear();
                foreach (string usuario in novos)
                    cmbDestinatario.Items.Add(usuario);

                int indice = novos.IndexOf(selecionado);
                cmbDestinatario.SelectedIndex = indice >= 0 ? indice : 0;
            }
            finally
            {
                cmbDestinatario.EndUpdate();
                carregandoDestinatarios = false;
            }
            return true;
        }

        private void AtualizarHistorico()
        {
            if (cmbDestinatario.SelectedItem == null)
                return;

            string selecionado = cmbDestinatario.SelectedItem.ToString();
            List<Mensagem> conversa = servico.ObterConversa(usuarioAtual.Apelido, selecionado);

            lstHistorico.BeginUpdate();
            lstHistorico.Items.Clear();
            foreach (Mensagem mensagem in conversa)
                lstHistorico.Items.Add(mensagem.ToString());
            if (lstHistorico.Items.Count > 0)
                lstHistorico.TopIndex = lstHistorico.Items.Count - 1;
            lstHistorico.EndUpdate();
        }

        private void Temporizador_Tick(object sender, EventArgs e)
        {
            try
            {
                bool usuariosAlterados = CarregarDestinatarios();
                int total = servico.Contar();
                if (usuariosAlterados || total != quantidadeMensagens)
                {
                    quantidadeMensagens = total;
                    AtualizarHistorico();
                }
            }
            catch (Exception ex)
            {
                // Arquivo ocupado ou erro passageiro: tenta de novo no próximo segundo, sem abrir caixa de mensagem.
                Debug.WriteLine("Falha ao atualizar: " + ex.Message);
            }
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            if (cmbDestinatario.SelectedItem == null)
            {
                MessageBox.Show("Selecione um destinatário.");
                return;
            }

            string destinatario = cmbDestinatario.SelectedItem.ToString();
            try
            {
                servico.Registrar(txtMensagem.Text, usuarioAtual.Apelido, destinatario, DateTime.Now);
                FuncoesEventos.RegistrarEnvio(usuarioAtual.Apelido, destinatario, txtMensagem.Text.Trim());
                txtMensagem.Clear();
                txtMensagem.Focus();
                quantidadeMensagens = servico.Contar();
                AtualizarHistorico();
            }
            catch (MensagemInvalidaException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (IOException)
            {
                MessageBox.Show("Não foi possível gravar a mensagem agora. Tente novamente.");
            }
        }

        private void cmbDestinatario_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!carregandoDestinatarios)
                AtualizarHistorico();
        }

        private void FormEnvio_FormClosed(object sender, FormClosedEventArgs e)
        {
            temporizador.Stop();
            temporizador.Dispose();
            FuncoesEventos.RegistrarSaida(usuarioAtual.Apelido);
        }
    }
}
