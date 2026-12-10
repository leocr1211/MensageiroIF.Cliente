using MensageiroIF.Excecoes;
using MensageiroIF.Infraestrutura;
using MensageiroIF.Servicos;

namespace MensageiroIF.Testes
{
    [TestClass]
    public sealed class ServicoDeHistoricoTestes
    {
        [TestMethod]
        public void Registrar_TextoVazio_LancaExcecaoENaoGrava()
        {
            RepositorioFalso repo = new RepositorioFalso();
            ServicoDeHistorico servico = new ServicoDeHistorico(repo);

            Assert.ThrowsExactly<MensagemInvalidaException>(
                () => servico.Registrar("   ", "ana", "bruno", DateTime.Now));
            Assert.AreEqual(0, repo.ContadorChamadas);
        }

        [TestMethod]
        public void Registrar_TextoMaiorQueOLimite_LancaExcecaoENaoGrava()
        {
            RepositorioFalso repo = new RepositorioFalso();
            ServicoDeHistorico servico = new ServicoDeHistorico(repo);
            string grande = new string('a', Constantes.LimiteMensagem + 1);

            Assert.ThrowsExactly<MensagemInvalidaException>(
                () => servico.Registrar(grande, "ana", "bruno", DateTime.Now));
            Assert.AreEqual(0, repo.ContadorChamadas);
        }

        [TestMethod]
        public void Registrar_TextoValido_GravaUmaVez()
        {
            RepositorioFalso repo = new RepositorioFalso();
            ServicoDeHistorico servico = new ServicoDeHistorico(repo);

            servico.Registrar("oi", "ana", "bruno", DateTime.Now);

            Assert.AreEqual(1, repo.ContadorChamadas);
        }

        [TestMethod]
        public void ObterConversa_ChatGeral_MostraSoMensagensDoChatGeral()
        {
            ServicoDeHistorico servico = new ServicoDeHistorico(new RepositorioEmMemoria());
            servico.Registrar("para todos", "ana", Constantes.ChatGeral, DateTime.Now);
            servico.Registrar("so para bruno", "ana", "bruno", DateTime.Now);

            var conversa = servico.ObterConversa("bruno", Constantes.ChatGeral);

            Assert.AreEqual(1, conversa.Count);
            Assert.AreEqual("para todos", conversa[0].Corpo);
        }

        [TestMethod]
        public void ObterConversa_Privada_MostraNosDoisSentidosEEscondeOutrasPessoas()
        {
            ServicoDeHistorico servico = new ServicoDeHistorico(new RepositorioEmMemoria());
            servico.Registrar("ana para bruno", "ana", "bruno", DateTime.Now);
            servico.Registrar("bruno para ana", "bruno", "ana", DateTime.Now);
            servico.Registrar("ana para carla", "ana", "carla", DateTime.Now);

            var conversa = servico.ObterConversa("ana", "bruno");

            Assert.AreEqual(2, conversa.Count);
        }

        [TestMethod]
        public void RepositorioEmArquivo_GuardaELista_MensagemComBarraEIntacta()
        {
            string caminho = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            try
            {
                ServicoDeHistorico servico = new ServicoDeHistorico(new RepositorioEmArquivo(caminho));

                servico.Registrar("linha com | barra", "ana", "bruno", DateTime.Now);
                var lista = servico.ObterConversa("ana", "bruno");

                Assert.AreEqual(1, lista.Count);
                Assert.AreEqual("linha com | barra", lista[0].Corpo);
            }
            finally
            {
                File.Delete(caminho);
            }
        }
    }
}
