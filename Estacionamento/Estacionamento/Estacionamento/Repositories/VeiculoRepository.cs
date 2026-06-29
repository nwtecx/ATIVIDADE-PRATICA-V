using Estacionamento.Data;
using Estacionamento.Enums;
using Estacionamento.Models;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace Estacionamento.Repositories
{
    public class VeiculoRepository
    {
        public int Inserir(Veiculo veiculo)
        {
            const string sql = @"
                INSERT INTO Veiculos (Placa, Modelo, Cor, Tipo)
                OUTPUT INSERTED.Id
                VALUES (@Placa, @Modelo, @Cor, @Tipo)";

            return Conexao.Executar(conn =>
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Placa", veiculo.Placa.ToUpper());
                    cmd.Parameters.AddWithValue("@Modelo", veiculo.Modelo);
                    cmd.Parameters.AddWithValue("@Cor", veiculo.Cor);
                    cmd.Parameters.AddWithValue("@Tipo", (int)veiculo.Tipo);
                    int id = (int)cmd.ExecuteScalar();
                    veiculo.Id = id;
                    return id;
                }
            });
        }

        public List<Veiculo> ListarTodos()
        {
            const string sql = "SELECT Id, Placa, Modelo, Cor, Tipo, CriadoEm FROM Veiculos ORDER BY Placa";
            return Conexao.Executar(conn =>
            {
                var lista = new List<Veiculo>();
                using (var cmd = new SqlCommand(sql, conn))
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read())
                        lista.Add(MapearVeiculo(rd));
                return lista;
            });
        }

        public Veiculo BuscarPorPlaca(string placa)
        {
            const string sql = "SELECT Id, Placa, Modelo, Cor, Tipo, CriadoEm FROM Veiculos WHERE Placa = @Placa";
            return Conexao.Executar(conn =>
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Placa", placa.ToUpper());
                    using (var rd = cmd.ExecuteReader())
                        return rd.Read() ? MapearVeiculo(rd) : null;
                }
            });
        }

        public Veiculo BuscarPorId(int id)
        {
            const string sql = "SELECT Id, Placa, Modelo, Cor, Tipo, CriadoEm FROM Veiculos WHERE Id = @Id";
            return Conexao.Executar(conn =>
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var rd = cmd.ExecuteReader())
                        return rd.Read() ? MapearVeiculo(rd) : null;
                }
            });
        }

        public void Excluir(int id)
        {
            const string sql = "DELETE FROM Veiculos WHERE Id = @Id";
            Conexao.Executar(conn =>
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        private static Veiculo MapearVeiculo(SqlDataReader rd)
        {
            var tipo = (TipoVeiculo)(byte)rd["Tipo"];
            Veiculo v;
            switch (tipo)
            {
                case TipoVeiculo.Carro: v = new Carro(); break;
                case TipoVeiculo.Moto: v = new Moto(); break;
                case TipoVeiculo.Caminhao: v = new Caminhao(); break;
                default: throw new InvalidOperationException("Tipo de veículo desconhecido: " + tipo);
            }
            v.Id = (int)rd["Id"];
            v.Placa = rd["Placa"].ToString();
            v.Modelo = rd["Modelo"].ToString();
            v.Cor = rd["Cor"].ToString();
            v.CriadoEm = (DateTime)rd["CriadoEm"];
            return v;
        }
    }
}
