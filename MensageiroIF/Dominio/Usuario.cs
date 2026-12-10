using System.Collections.Generic;

namespace MensageiroIF.Dominio
{
    public class Usuario
    {
        public string Apelido { get; set; } = string.Empty;
        private List<Usuario> contatos = new List<Usuario>();
        public void AdicionarContato(Usuario outro)
        {
            contatos.Add(outro);
        }
        public Usuario(string apelido)
        {
            Apelido = apelido;
        }
    }
}
