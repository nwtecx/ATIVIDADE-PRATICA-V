using Estacionamento.Repositories;
using System;
using System.Windows.Forms;

namespace Estacionamento.Forms
{
    public partial class FormTicketsAtivos : Form
    {
        private readonly TicketRepository _repo = new TicketRepository();

        public FormTicketsAtivos()
        {
            InitializeComponent();
            CarregarDados();
        }

        private void CarregarDados()
        {
            try
            {
                var lista = _repo.ListarAtivos();
                dgvTickets.Rows.Clear();
                var agora = DateTime.Now;
                foreach (var t in lista)
                {
                    var perm = agora - t.HoraEntrada;
                    var prev = t.Veiculo != null ? t.Veiculo.CalcularValor(t.HoraEntrada, agora) : 0m;
                    dgvTickets.Rows.Add(
                        t.Codigo,
                        t.Veiculo?.Placa ?? "—",
                        t.Veiculo?.Modelo ?? "—",
                        t.Veiculo?.Tipo.ToString() ?? "—",
                        t.Vaga,
                        t.HoraEntrada.ToString("HH:mm:ss"),
                        string.Format("{0}h {1}min", (int)perm.TotalHours, perm.Minutes),
                        prev.ToString("C")
                    );
                }
                lblTotal.Text = string.Format("{0} veículo(s) no estacionamento agora", lista.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar tickets:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e) => CarregarDados();
        private void btnFechar_Click(object sender, EventArgs e) => this.Close();
    }
}
