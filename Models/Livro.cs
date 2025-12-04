using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02.Models
{
    //FEITO POR Eduardo Miranda - CB3026604 Cauã Barros - CB3025179
    public class Livro
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Autor { get; set; }
        public string EmailAutor { get; set; }
        public string ISBN { get; set; }
    }
}
