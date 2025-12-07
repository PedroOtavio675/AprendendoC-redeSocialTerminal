using crud2Treinado.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud2Treinado.Interface
{
    class InicializadorConsole
    {
        private CadastroUsuariosView _cadastroUsuariosView;
        private LoginUsuarioView _loginUsuarioView;
        private CriarPublicacaoView _criarPublicacaoView;

        public InicializadorConsole() { 
         _cadastroUsuariosView = new CadastroUsuariosView();
        _loginUsuarioView = new LoginUsuarioView();
        _criarPublicacaoView = new CriarPublicacaoView();
        }
        public void Iniciar()
        {
          


            bool exe = true;

            while (exe)
            {
                Console.WriteLine("\n--- Rede social do Pedro ---");
                Console.WriteLine("1. Cadastrar-se");
                Console.WriteLine("2. Entrar (Login)");
                Console.WriteLine("3. Encerrar progama");
                string opcao = Console.ReadLine();
                switch (opcao)
                {
                        case "1":
                        Console.WriteLine(_cadastroUsuariosView.CadastarUsuarioView());
                        break;

                        case "2":
                        if (_loginUsuarioView.LoginView())
                        {
                            Console.WriteLine("Login efetuado com sucesso");
                            Console.WriteLine("");
                            Console.WriteLine("\n--- Você está na Rede Social do Pedro ---");
                            Console.WriteLine("1. Ver publicações");
                            Console.WriteLine("2. Criar publicação");
                            Console.WriteLine("3. Sair");
                            string opcaoDentroDoSite = Console.ReadLine();
                            bool exeDentroDoSite = true;

                            switch (opcaoDentroDoSite)
                            {
                                case "1":

                                    break;
                                    case "2":
                                    Console.WriteLine(_criarPublicacaoView.PublicacaoView());
                                    break;
                                case "3":
                                    Console.WriteLine("Você saiu do site");
                                    exeDentroDoSite = false;
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Credenciais incorreta, tente novamente ou cadastre-se");
                        }
                        break;
                    case "3":
                        Console.WriteLine("Progama encerrado");
                        exe = false;
                        break;
                }
            }

        }
    }
        
}
