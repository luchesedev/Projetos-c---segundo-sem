using System.Data.SQLite;

namespace cadastro_com_forms_e_banco_de_dados
{

    public partial class Form1 : Form
    {
        static string connectionString = "Data Source=estoque.db;Version=3;";
        List<Produto> produtos = new List<Produto>();
        int indexAtual = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void criartabela()
        {

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Produtos (ID INTEGER PRIMARY KEY AUTOINCREMENT, Nome TEXT NOT NULL, Quantidade INTEGER NOT NULL, Preco REAL NOT NULL, Grupo TEXT NOT NULL)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
                sql = @"CREATE TABLE IF NOT EXISTS Produtos (ID INTEGER PRIMARY KEY AUTOINCREMENT, Nome TEXT NOT NULL, Quantidade INTEGER NOT NULL, Preco REAL NOT NULL, Grupo TEXT NOT NULL)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        void CarregarProdutos()
        {
            produtos.Clear();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Produtos", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    produtos.Add(new Produto
                    {
                        ID = reader.GetInt32(0),
                        Nome = reader.GetString(1),
                        Quantidade = reader.GetInt32(2),
                        Preco = reader.GetDouble(3),
                        Grupo = reader.GetString(4)
                    });
                }
            }
            if (produtos.Count > 0)
                MostrarProduto(0);
            else
                lblStatus.Text = "Nenhum produto encontrado.";
        }
        void MostrarProduto(int indice)
        {
            if (indice < 0 || indice >= produtos.Count) return;
            var p = produtos[indice];
            txtId.Text = p.ID.ToString();
            txtNome.Text = p.Nome;
            txtquantidade.Text = p.Quantidade.ToString();
            txtPreco.Text = p.Preco.ToString("F2");
            txtGrupo.Text = p.Grupo;
            lblStatus.Text = $"Exibindo {indice + 1} de {produtos.Count}";
            if (p.Quantidade < 5)
                lblStatus.Text += " - ⚠  Estoque baixo!";
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
