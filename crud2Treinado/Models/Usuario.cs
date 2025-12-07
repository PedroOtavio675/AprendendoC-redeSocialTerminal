using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud2Treinado.Models
{
    internal class Usuario
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }

        public Usuario(Guid id, string nome, string email, string senha)
        {
            Nome = nome;
            Id = id;
            Email = email;
            Senha = senha;
        }
    }
}
