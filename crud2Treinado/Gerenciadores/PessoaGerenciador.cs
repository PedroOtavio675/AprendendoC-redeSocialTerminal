using crud2Treinado.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud2Treinado.Gerenciadores
{
    class PessoaGerenciador
    {
        //Isso cria uma lista de objetos do tipo usuário, statica 
        private static List<Usuario> _usuarios = new List<Usuario>();
        public bool CadastrarPessoa(string nome, string email, string senha)
        {
            Guid novoId = Guid.NewGuid();
            Usuario novoUsuarioInstancia = new Usuario(novoId, nome, email, senha);

            foreach(var u in _usuarios)
            {
                if(u.Email == novoUsuarioInstancia.Email)
                {
                    return false;
                }
            }

            _usuarios.Add(novoUsuarioInstancia);
            return true;
        }
        public bool FazerLogin(string email, string senha)
        {
            foreach (var u in _usuarios)
            {
                if (u.Email == email)
                {
                 return true;
                }

            }
            return false;
        }
    }
   

}
