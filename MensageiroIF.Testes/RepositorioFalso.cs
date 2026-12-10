using MensageiroIF.Contratos;
using MensageiroIF.Dominio;

namespace MensageiroIF.Testes
{
    // Repositório só para testes: conta quantas vezes foi chamado, sem tocar em arquivos.
    public class RepositorioFalso : IRepositorioDeMensagens
    {
        public int ContadorChamadas { get; private set; }

        public void Guardar(Mensagem m)
        {
            ContadorChamadas++;
        }

        public List<Mensagem> Listar()
        {
            return new List<Mensagem>();
        }
    }
}
