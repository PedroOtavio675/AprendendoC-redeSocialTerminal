using crud2Treinado.Gerenciadores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud2Treinado.Views
{
    internal class CriarPublicacaoView
    {
        PublicacoesGerenciador _publicacoesGerenciador;

        public CriarPublicacaoView()
        {
            _publicacoesGerenciador = new PublicacoesGerenciador();
        }
        public string PublicacaoView() {
            Console.WriteLine("----- Criar Publicação -----");
            Console.WriteLine("Digite 'sair' para sair");
            string titulo = null;
            string conteudo = null;

            do
            {
                Console.WriteLine("Qual o título?:");
                titulo = Console.ReadLine();
                if(titulo == "sair")
                {
                    break;
                }
                Console.WriteLine("Qual o conteudo?:");
                conteudo = Console.ReadLine();
                if (conteudo == "sair")
                {
                    break;
                }
            } while(titulo == null || conteudo == null);

            if(titulo == "sair" || conteudo == "sair")
            {
                throw new Exception("Você concelou a criação da publicação");
            }


            return _publicacoesGerenciador.CriarPublicacao(titulo, conteudo) != null ? "Publicação criada com sucesso!" : "Ocorreu um erro ao publicar!";
        }
    }
}
