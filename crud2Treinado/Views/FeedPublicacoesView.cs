using crud2Treinado.Gerenciadores;
using crud2Treinado.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud2Treinado.Views
{
    internal class FeedPublicacoesView
    {
        PublicacoesGerenciador _publicacoesGerenciador;

        public FeedPublicacoesView()
        {
            _publicacoesGerenciador = new PublicacoesGerenciador();
        }

        public List<Publicacao> TodasPublicacoes = new List<Publicacao>();
        
         public void FeedView()
        {
            TodasPublicacoes = _publicacoesGerenciador.MostrarPublicacoes();
            Console.WriteLine("------- Publicações --------");
            
            foreach(var p in TodasPublicacoes)
            {
                Console.WriteLine("--------------------------");
                Console.WriteLine($"---- Publicação: {p.Id} ----");
                Console.WriteLine("--------------------------");
                Console.WriteLine($"---- Título: {p.Titulo} ----"); 
                Console.WriteLine(p.Conteudo);
            }
         
        }
    }
}
