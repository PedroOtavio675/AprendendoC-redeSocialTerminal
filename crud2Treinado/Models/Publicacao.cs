using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud2Treinado.Models
{
    internal class Publicacao
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; }
        public string Conteudo { get; set; }

        public DateTime Data {  get; set; } = DateTime.Now;

        public Publicacao(Guid id, string titulo, string conteudo, DateTime data)
        {
            Id = id;
            Titulo = titulo;
            Conteudo = conteudo;
            Data = data;
        }
    }
}
