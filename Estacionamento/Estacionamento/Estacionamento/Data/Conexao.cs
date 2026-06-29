using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Estacionamento.Data
{
    public class Conexao : IDisposable
    {
        private SqlConnection _connection;
        private bool _disposed = false;

        private static readonly string DefaultConnectionString =
            "Server=localhost\\SQLEXPRESS;Database=EstacionamentoDB;Integrated Security=True;TrustServerCertificate=True;";

        public static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings["EstacionamentoDB"];
                return cs?.ConnectionString ?? DefaultConnectionString;
            }
        }

        public SqlConnection GetConnection()
        {
            if (_connection == null || _connection.State == ConnectionState.Closed)
            {
                _connection = new SqlConnection(ConnectionString);
                _connection.Open();
            }
            return _connection;
        }

        public static T Executar<T>(Func<SqlConnection, T> acao)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                return acao(conn);
            }
        }

        public static void Executar(Action<SqlConnection> acao)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                acao(conn);
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing) _connection?.Dispose();
                _disposed = true;
            }
        }
    }
}
