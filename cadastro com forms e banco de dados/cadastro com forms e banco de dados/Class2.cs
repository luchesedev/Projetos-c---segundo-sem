using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace cadastro_com_forms_e_banco_de_dados
{
    internal class Produto
    {
        public int ID;
        public string Nome;
        public int Quantidade;
        public double Preco;
        public string Grupo;

        public Produto()
        {
        }

        Produto(int ID, string Nome, int Quantidade,double Preco,string Grupo)
        {
            this.ID = ID;
            this.Nome = Nome;
            this.Quantidade = Quantidade;
            this.Preco = Preco;
            this.Grupo = Grupo;
        }
    }
}
