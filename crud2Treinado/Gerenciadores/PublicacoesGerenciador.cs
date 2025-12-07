using crud2Treinado.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud2Treinado.Gerenciadores
{
    internal class PublicacoesGerenciador
    {
        private static List<Publicacao> publicacoes = new List<Publicacao>();
        
        public List<Publicacao> MostrarPublicacoes()
        {
            return publicacoes;
        }
        public Publicacao CriarPublicacao(string titulo, string conteudo)
        {
            Guid id = Guid.NewGuid();
            DateTime data = DateTime.Now;
            Publicacao novaPublicacao = new Publicacao(id, titulo, conteudo, data);

            if (novaPublicacao.Titulo == null || novaPublicacao.Conteudo == null)
            {
                throw new Exception("Não foi possivel criar publicação!");
            }
            else
            {
                publicacoes.Add(novaPublicacao);
            }
            return novaPublicacao;
        }
    }
}
