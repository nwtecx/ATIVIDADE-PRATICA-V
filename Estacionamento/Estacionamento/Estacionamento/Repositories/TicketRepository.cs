using Estacionamento.Data;
using Estacionamento.Enums;
using Estacionamento.Models;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace Estacionamento.Repositories
{
    public class TicketRepository
    {
        private readonly VeiculoRepository _veiculoRepo = new VeiculoRepository();

        public int Inserir(Ticket ticket)
        {
            const string sql = @"
                INSERT INTO Tickets (Codigo, VeiculoId, Vaga, HoraEntrada, Status)
                OUTPUT INSERTED.Id
                VALUES (@Codigo, @VeiculoId, @Vaga, @HoraEntrada, @Status)";

            return Conexao.Executar(conn =>
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Codigo", ticket.Codigo);
                    cmd.Parameters.AddWithValue("@VeiculoId", ticket.VeiculoId);
                    cmd.Parameters.AddWithValue("@Vaga", ticket.Vaga);
                    cmd.Parameters.AddWithValue("@HoraEntrada", ticket.HoraEntrada);
                    cmd.Parameters.AddWithValue("@Status", (int)ticket.Status);
                    int id = (int)cmd.ExecuteScalar();
                    ticket.Id = id;
                    return id;
                }
            });
        }

        public void AtualizarSaida(Ticket ticket)
        {
            const string sql = @"
                UPDATE Tickets
                SET HoraSaida  = @HoraSaida,
                    ValorTotal = @ValorTotal,
                    Status     = @Status
                WHERE Id = @Id";

            Conexao.Executar(conn =>
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@HoraSaida", (object)ticket.HoraSaida ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ValorTotal", (object)ticket.ValorTotal ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", (int)ticket.Status);
                    cmd.Parameters.AddWithValue("@Id", ticket.Id);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        public Ticket BuscarPorCodigo(string codigo)
        {
            const string sql = @"
                SELECT t.Id, t.Codigo, t.VeiculoId, t.Vaga, t.HoraEntrada,
                       t.HoraSaida, t.ValorTotal, t.Status, t.CriadoEm
                FROM   Tickets t
                WHERE  t.Codigo = @Codigo";

            return Conexao.Executar(conn =>
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Codigo", codigo);
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) return null;
                        var t = MapearTicket(rd);
                        rd.Close();
                        t.Veiculo = _veiculoRepo.BuscarPorId(t.VeiculoId);
                        return t;
                    }
                }
            });
        }

        public Ticket BuscarTicketAbertoPorPlaca(string placa)
        {
            const string sql = @"
                SELECT t.Id, t.Codigo, t.VeiculoId, t.Vaga, t.HoraEntrada,
                       t.HoraSaida, t.ValorTotal, t.Status, t.CriadoEm
                FROM   Tickets t
                JOIN   Veiculos v ON v.Id = t.VeiculoId
                WHERE  v.Placa  = @Placa
                  AND  t.Status = 0";

            return Conexao.Executar(conn =>
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Placa", placa.ToUpper());
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) return null;
                        var t = MapearTicket(rd);
                        rd.Close();
                        t.Veiculo = _veiculoRepo.BuscarPorId(t.VeiculoId);
                        return t;
                    }
                }
            });
        }

        public List<Ticket> ListarAtivos()
        {
            const string sql = @"
                SELECT t.Id, t.Codigo, t.VeiculoId, t.Vaga, t.HoraEntrada,
                       t.HoraSaida, t.ValorTotal, t.Status, t.CriadoEm
                FROM   Tickets t
                WHERE  t.Status = 0
                ORDER BY t.HoraEntrada";

            return Conexao.Executar(conn =>
            {
                var lista = new List<Ticket>();
                using (var cmd = new SqlCommand(sql, conn))
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read())
                        lista.Add(MapearTicket(rd));

                foreach (var t in lista)
                    t.Veiculo = _veiculoRepo.BuscarPorId(t.VeiculoId);
                return lista;
            });
        }

        public List<Ticket> ListarTodos()
        {
            const string sql = @"
                SELECT t.Id, t.Codigo, t.VeiculoId, t.Vaga, t.HoraEntrada,
                       t.HoraSaida, t.ValorTotal, t.Status, t.CriadoEm
                FROM   Tickets t
                ORDER BY t.HoraEntrada DESC";

            return Conexao.Executar(conn =>
            {
                var lista = new List<Ticket>();
                using (var cmd = new SqlCommand(sql, conn))
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read())
                        lista.Add(MapearTicket(rd));

                foreach (var t in lista)
                    t.Veiculo = _veiculoRepo.BuscarPorId(t.VeiculoId);
                return lista;
            });
        }

        public int InserirPagamento(Pagamento pagamento)
        {
            const string sql = @"
                INSERT INTO Pagamentos (TicketId, Valor, Tipo, DataHora, Troco, StatusAprovado)
                OUTPUT INSERTED.Id
                VALUES (@TicketId, @Valor, @Tipo, @DataHora, @Troco, @StatusAprovado)";

            return Conexao.Executar(conn =>
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TicketId", pagamento.TicketId);
                    cmd.Parameters.AddWithValue("@Valor", pagamento.Valor);
                    cmd.Parameters.AddWithValue("@Tipo", (int)pagamento.Tipo);
                    cmd.Parameters.AddWithValue("@DataHora", pagamento.DataHora);
                    cmd.Parameters.AddWithValue("@Troco", (object)pagamento.Troco ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@StatusAprovado", pagamento.StatusAprovado);
                    int id = (int)cmd.ExecuteScalar();
                    pagamento.Id = id;
                    return id;
                }
            });
        }

        private static Ticket MapearTicket(SqlDataReader rd)
        {
            return new Ticket
            {
                Id = (int)rd["Id"],
                Codigo = rd["Codigo"].ToString(),
                VeiculoId = (int)rd["VeiculoId"],
                Vaga = rd["Vaga"].ToString(),
                HoraEntrada = (DateTime)rd["HoraEntrada"],
                HoraSaida = rd["HoraSaida"] == DBNull.Value ? (DateTime?)null : (DateTime)rd["HoraSaida"],
                ValorTotal = rd["ValorTotal"] == DBNull.Value ? (decimal?)null : (decimal)rd["ValorTotal"],
                Status = (StatusTicket)(byte)rd["Status"],
                CriadoEm = (DateTime)rd["CriadoEm"]
            };
        }
    }
}
