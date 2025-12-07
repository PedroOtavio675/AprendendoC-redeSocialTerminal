using crud2Treinado.Gerenciadores;
using crud2Treinado.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud2Treinado.Views
{
    class CadastroUsuariosView
    {
        PessoaGerenciador _pessoaGerenciador;

        public CadastroUsuariosView()
        {
            _pessoaGerenciador = new PessoaGerenciador();
        }
        public string CadastarUsuarioView()
        {
            string nome = null;
            string email = null;
            string senha = null;
            do
            {
                Console.WriteLine("Qual o seu nome?:");
                nome = Console.ReadLine();
                Console.WriteLine("Qual o seu Email?:");
                email = Console.ReadLine();
                Console.WriteLine("Faça uma senha:");
                senha = Console.ReadLine();
            }while(nome == null && email == null && senha == null);




            return _pessoaGerenciador.CadastrarPessoa(nome, email, senha) ? "Cadastro efetuado com sucesso" : "Ocorreu um erro";
        }
    }
}
