using Estacionamento.Enums;
using System;

namespace Estacionamento.Models
{
    public class Pagamento
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public decimal Valor { get; set; }
        public TipoPagamento Tipo { get; set; }
        public DateTime DataHora { get; set; } = DateTime.Now;
        public decimal? Troco { get; set; }
        public bool StatusAprovado { get; set; } = true;
        public Ticket Ticket { get; set; }

        public static Pagamento Processar(Ticket ticket, TipoPagamento tipo, decimal valorEntregue)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket));

            if (ticket.ValorTotal == null)
                throw new InvalidOperationException("O ticket ainda não possui valor calculado. Registre a saída antes de pagar.");

            if (ticket.Status == StatusTicket.Pago)
                throw new InvalidOperationException("Este ticket já foi pago.");

            if (ticket.Status == StatusTicket.Cancelado)
                throw new InvalidOperationException("Este ticket foi cancelado e não pode ser pago.");

            decimal valorDevido = ticket.ValorTotal.Value;

            var pagamento = new Pagamento
            {
                TicketId = ticket.Id,
                Ticket = ticket,
                Tipo = tipo,
                DataHora = DateTime.Now
            };

            if (tipo == TipoPagamento.Dinheiro)
            {
                if (valorEntregue < valorDevido)
                    throw new InvalidOperationException(
                        $"Valor insuficiente. Devido: {valorDevido:C} | Entregue: {valorEntregue:C}");

                pagamento.Valor = valorDevido;
                pagamento.Troco = valorEntregue - valorDevido;
                pagamento.StatusAprovado = true;
            }
            else
            {
                if (valorEntregue != valorDevido)
                    throw new InvalidOperationException(
                        $"Para pagamento em cartão, o valor deve ser exatamente {valorDevido:C}.");

                pagamento.Valor = valorDevido;
                pagamento.Troco = null;
                pagamento.StatusAprovado = true;
            }

            ticket.Status = StatusTicket.Pago;
            return pagamento;
        }

        public override string ToString()
        {
            string troco = Troco.HasValue ? $" | Troco: {Troco:C}" : "";
            return $"Pagamento {Tipo} | {Valor:C} | {DataHora:dd/MM/yyyy HH:mm}{troco}";
        }
    }
}
