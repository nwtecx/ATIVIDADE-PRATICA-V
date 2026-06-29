using Estacionamento.Enums;
using System;

namespace Estacionamento.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public int VeiculoId { get; set; }
        public Veiculo Veiculo { get; set; }
        public string Vaga { get; set; }
        public DateTime HoraEntrada { get; set; } = DateTime.Now;
        public DateTime? HoraSaida { get; set; }
        public decimal? ValorTotal { get; set; }
        public StatusTicket Status { get; set; } = StatusTicket.Aberto;
        public DateTime CriadoEm { get; set; } = DateTime.Now;
        public Pagamento Pagamento { get; set; }

        public static string GerarCodigo() =>
            $"TK{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(10, 99)}";

        public void RegistrarSaida(DateTime horaSaida)
        {
            if (Status != StatusTicket.Aberto)
                throw new InvalidOperationException("Este ticket já foi encerrado.");

            if (horaSaida < HoraEntrada)
                throw new ArgumentException("Horário de saída inválido.");

            HoraSaida = horaSaida;
            ValorTotal = Veiculo.CalcularValor(HoraEntrada, horaSaida);
        }

        public TimeSpan Permanencia =>
            (HoraSaida ?? DateTime.Now) - HoraEntrada;

        public override string ToString() =>
            $"Ticket {Codigo} | Vaga {Vaga} | Entrada: {HoraEntrada:HH:mm} | Status: {Status}";
    }
}
