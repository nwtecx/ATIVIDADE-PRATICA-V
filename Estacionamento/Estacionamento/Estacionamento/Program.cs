using Estacionamento.Data;
using Estacionamento.Forms;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace Estacionamento
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (!TestarConexao())
            {
                MessageBox.Show(
                    "Não foi possível conectar ao banco de dados.\n\n" +
                    "Verifique:\n" +
                    "  • Se o SQL Server está em execução\n" +
                    "  • A connection string em App.config\n" +
                    "  • Se o banco EstacionamentoDB foi criado (execute Scripts\\01_CreateSchema.sql)",
                    "Erro de Conexão",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FormPrincipal());
        }

        private static bool TestarConexao()
        {
            try
            {
                using (var conn = new SqlConnection(Conexao.ConnectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
