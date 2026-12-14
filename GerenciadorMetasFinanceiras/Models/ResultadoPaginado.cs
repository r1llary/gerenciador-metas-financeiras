using System;
using System.Collections.Generic;
using System.Text;

namespace GerenciadorMetasFinanceiras.Core.Models
{
    public class ResultadoPaginado<T>
    {
        public List<T> Itens { get; set; } = new List<T>();
        public int TotalRegistros { get; set; }
        public int Pagina { get; set; }
        public int TamanhoPagina { get; set; }
        public int TotalPaginas => (int)Math.Ceiling(TotalRegistros / (double)TamanhoPagina);
    }
}
