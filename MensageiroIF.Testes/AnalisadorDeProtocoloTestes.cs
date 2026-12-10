using MensageiroIF.Dominio;
using MensageiroIF.Excecoes;
using MensageiroIF.Infraestrutura;

namespace MensageiroIF.Testes
{
    [TestClass]
    public sealed class AnalisadorDeProtocoloTestes
    {
        private readonly AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();

        [TestMethod]
        public void Analisar_LinhaValida_DevolveTodosOsCampos()
        {
            MensagemTexto m = analisador.Analisar("ENVIAR|ana|bruno|2026-10-20T14:32:10|bom dia");

            Assert.AreEqual("ana", m.Remetente);
            Assert.AreEqual("bruno", m.Destinatario);
            Assert.AreEqual("bom dia", m.Corpo);
            Assert.AreEqual(new DateTime(2026, 10, 20, 14, 32, 10), m.Data);
        }

        [TestMethod]
        public void Analisar_ConteudoComBarra_MantemConteudoInteiro()
        {
            MensagemTexto m = analisador.Analisar("ENVIAR|ana|bruno|2026-10-20T14:32|a|b|c");

            Assert.AreEqual("a|b|c", m.Corpo);
        }

        [TestMethod]
        public void Analisar_LinhaVazia_LancaExcecao()
        {
            Assert.ThrowsExactly<ProtocoloInvalidoException>(() => analisador.Analisar("  "));
        }

        [TestMethod]
        public void Analisar_ComandoErrado_LancaExcecao()
        {
            Assert.ThrowsExactly<ProtocoloInvalidoException>(
                () => analisador.Analisar("RECEBER|ana|bruno|2026-10-20T14:32|oi"));
        }

        [TestMethod]
        public void Analisar_CamposInsuficientes_LancaExcecao()
        {
            Assert.ThrowsExactly<ProtocoloInvalidoException>(
                () => analisador.Analisar("ENVIAR|ana|bruno|2026-10-20T14:32"));
        }

        [TestMethod]
        public void Analisar_DataInvalida_LancaExcecao()
        {
            Assert.ThrowsExactly<ProtocoloInvalidoException>(
                () => analisador.Analisar("ENVIAR|ana|bruno|ontem|oi"));
        }

        [TestMethod]
        public void Analisar_DestinatarioVazio_LancaExcecao()
        {
            Assert.ThrowsExactly<ProtocoloInvalidoException>(
                () => analisador.Analisar("ENVIAR|ana||2026-10-20T14:32|oi"));
        }
    }
}
