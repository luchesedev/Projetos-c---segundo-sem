using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cadastro_com_forms_e_banco_de_dados
{
    public static class DatabaseHelper
    {
        private static string connectionString = "Data Source=estoque.db;Version=3;"; 
 public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}
