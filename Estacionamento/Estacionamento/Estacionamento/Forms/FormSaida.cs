using Estacionamento.Enums;
using Estacionamento.Models;
using Estacionamento.Repositories;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace Estacionamento.Forms
{
    public partial class FormSaida : Form
    {
        private readonly TicketRepository _ticketRepo = new TicketRepository();
        private Ticket _ticketAtual = null;

        public FormSaida()
        {
            InitializeComponent();
            cmbTipoPagamento.SelectedIndex = 0;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string termo = txtBusca.Text.Trim().ToUpper();
                if (string.IsNullOrEmpty(termo))
                    throw new InvalidOperationException("Informe a placa ou o código do ticket.");

                _ticketAtual = _ticketRepo.BuscarPorCodigo(termo)
                            ?? _ticketRepo.BuscarTicketAbertoPorPlaca(termo);

                if (_ticketAtual == null)
                    throw new InvalidOperationException($"Nenhum ticket aberto encontrado para '{termo}'.");

                AtualizarPainelTicket();
                pnlTicketInfo.Visible = true;
                grpPagamento.Enabled = true;
                btnConfirmar.Enabled = true;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LimparTicketInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LimparTicketInfo();
            }
        }

        private void AtualizarPainelTicket()
        {
            var agora = DateTime.Now;
            var perm = agora - _ticketAtual.HoraEntrada;
            var prev = _ticketAtual.Veiculo.CalcularValor(_ticketAtual.HoraEntrada, agora);
            bool isento = perm.TotalMinutes <= 15;

            lblInfoCodigo.Text = _ticketAtual.Codigo;
            lblInfoVeiculo.Text = $"{_ticketAtual.Veiculo?.Placa}  —  {_ticketAtual.Veiculo?.Modelo}";
            lblInfoVaga.Text = _ticketAtual.Vaga;
            lblInfoEntrada.Text = _ticketAtual.HoraEntrada.ToString("dd/MM/yyyy  HH:mm:ss");
            lblInfoPermanencia.Text = $"{(int)perm.TotalHours}h  {perm.Minutes}min  {perm.Seconds}s";
            lblInfoValor.Text = isento
                ? "R$ 0,00  (dentro da tolerância de 15 min)"
                : prev.ToString("C");

            lblInfoValor.ForeColor = isento
                ? System.Drawing.Color.FromArgb(46, 139, 87)
                : System.Drawing.Color.FromArgb(180, 30, 30);

            txtValorEntregue.Text = prev.ToString("F2", CultureInfo.InvariantCulture);
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_ticketAtual == null)
                    throw new InvalidOperationException("Busque um ticket primeiro.");

                if (!decimal.TryParse(
                        txtValorEntregue.Text.Replace(",", "."),
                        NumberStyles.Any, CultureInfo.InvariantCulture,
                        out decimal valorEntregue))
                    throw new InvalidOperationException("Valor entregue inválido.");

                var tipo = cmbTipoPagamento.SelectedIndex == 0
                    ? TipoPagamento.Dinheiro : TipoPagamento.Cartao;

                _ticketAtual.RegistrarSaida(DateTime.Now);
                _ticketRepo.AtualizarSaida(_ticketAtual);

                var pag = Pagamento.Processar(_ticketAtual, tipo, valorEntregue);
                pag.TicketId = _ticketAtual.Id;
                _ticketRepo.InserirPagamento(pag);

                _ticketRepo.AtualizarSaida(_ticketAtual);

                var perm = _ticketAtual.HoraSaida.Value - _ticketAtual.HoraEntrada;
                lblCpvCodigo.Text = _ticketAtual.Codigo;
                lblCpvVeiculo.Text = $"{_ticketAtual.Veiculo?.Placa}  —  {_ticketAtual.Veiculo?.Modelo}";
                lblCpvEntrada.Text = _ticketAtual.HoraEntrada.ToString("HH:mm:ss");
                lblCpvSaida.Text = _ticketAtual.HoraSaida.Value.ToString("HH:mm:ss");
                lblCpvPermanencia.Text = $"{(int)perm.TotalHours}h {perm.Minutes}min";
                lblCpvValor.Text = pag.Valor.ToString("C");
                lblCpvForma.Text = tipo.ToString();
                lblCpvTroco.Text = pag.Troco.HasValue && pag.Troco > 0 ? pag.Troco.Value.ToString("C") : "—";

                pnlComprovante.Visible = true;
                grpPagamento.Enabled = false;
                btnConfirmar.Enabled = false;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro inesperado:\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNovaBusca_Click(object sender, EventArgs e) => Limpar();

        private void btnFechar_Click(object sender, EventArgs e) => this.Close();

        private void cmbTipoPagamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblTrocoLabel.Visible = cmbTipoPagamento.SelectedIndex == 0;
            txtValorEntregue.ReadOnly = cmbTipoPagamento.SelectedIndex != 0;
        }

        private void txtBusca_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnBuscar_Click(sender, e);
        }

        private void Limpar()
        {
            txtBusca.Clear();
            txtValorEntregue.Clear();
            _ticketAtual = null;
            pnlTicketInfo.Visible = false;
            pnlComprovante.Visible = false;
            grpPagamento.Enabled = false;
            btnConfirmar.Enabled = false;
            cmbTipoPagamento.SelectedIndex = 0;
            txtBusca.Focus();
        }

        private void LimparTicketInfo()
        {
            _ticketAtual = null;
            pnlTicketInfo.Visible = false;
            grpPagamento.Enabled = false;
            btnConfirmar.Enabled = false;
        }
    }
}
