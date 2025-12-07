using crud2Treinado.Gerenciadores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud2Treinado.Views
{
    internal class LoginUsuarioView
    {
        PessoaGerenciador _pessoaGerenciador;

        public LoginUsuarioView()
        {
            _pessoaGerenciador = new PessoaGerenciador();
        }
        public bool LoginView()
        {
            string email = null;
            string senha = null;
            do
            {
                Console.WriteLine("Qual o seu Email?:");
                email = Console.ReadLine();
                Console.WriteLine("Qual sua senha?:");
                senha = Console.ReadLine();
            } while (email == null && senha == null);

            if(_pessoaGerenciador.FazerLogin(email, senha))
            {
                return true;
            }
            else
            {
                return false;
            }

        }
    }
}
