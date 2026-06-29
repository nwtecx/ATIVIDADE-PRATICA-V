using Estacionamento.Enums;
using Estacionamento.Repositories;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Estacionamento.Forms
{
    public partial class FormHistorico : Form
    {
        private readonly TicketRepository _repo = new TicketRepository();

        public FormHistorico()
        {
            InitializeComponent();
            CarregarDados();
        }

        private void CarregarDados()
        {
            try
            {
                var lista = _repo.ListarTodos();
                dgvHistorico.Rows.Clear();
                decimal totalArrecadado = 0m;

                foreach (var t in lista)
                {
                    var perm = (t.HoraSaida ?? DateTime.Now) - t.HoraEntrada;
                    totalArrecadado += t.ValorTotal ?? 0m;
                    dgvHistorico.Rows.Add(
                        t.Codigo,
                        t.Veiculo?.Placa ?? "—",
                        t.Veiculo?.Modelo ?? "—",
                        t.Veiculo?.Tipo.ToString() ?? "—",
                        t.Vaga,
                        t.HoraEntrada.ToString("dd/MM/yyyy HH:mm"),
                        t.HoraSaida.HasValue ? t.HoraSaida.Value.ToString("dd/MM/yyyy HH:mm") : "—",
                        string.Format("{0}h {1}min", (int)perm.TotalHours, perm.Minutes),
                        t.ValorTotal.HasValue ? t.ValorTotal.Value.ToString("C") : "—",
                        t.Status.ToString()
                    );
                }

                int pagos = lista.Count(x => x.Status == StatusTicket.Pago);
                int abertos = lista.Count(x => x.Status == StatusTicket.Aberto);
                lblResumo.Text = string.Format(
                    "Total: {0}  |  Pagos: {1}  |  Em aberto: {2}  |  Arrecadado: {3}",
                    lista.Count, pagos, abertos, totalArrecadado.ToString("C"));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar histórico:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e) => CarregarDados();
        private void btnFechar_Click(object sender, EventArgs e) => this.Close();
    }
}
