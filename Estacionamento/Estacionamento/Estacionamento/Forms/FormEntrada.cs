using Estacionamento.Models;
using Estacionamento.Repositories;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Estacionamento.Forms
{
    public partial class FormEntrada : Form
    {
        private readonly VeiculoRepository _veiculoRepo = new VeiculoRepository();
        private readonly TicketRepository _ticketRepo = new TicketRepository();
        private Veiculo _veiculoAtual = null;

        public FormEntrada()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string placa = txtPlaca.Text.Trim().ToUpper();
                if (string.IsNullOrEmpty(placa))
                    throw new InvalidOperationException("Informe a placa do veículo.");

                _veiculoAtual = _veiculoRepo.BuscarPorPlaca(placa);
                if (_veiculoAtual == null)
                    throw new InvalidOperationException(
                        $"Veículo com placa '{placa}' não encontrado.\nCadastre o veículo antes de registrar a entrada.");

                lblVeiculoNome.Text = $"{_veiculoAtual.Modelo}";
                lblVeiculoCor.Text = $"Cor: {_veiculoAtual.Cor}";
                lblVeiculoTipo.Text = $"Tipo: {_veiculoAtual.Tipo}";
                lblVeiculoTarifa.Text = $"Tarifa: {_veiculoAtual.ValorPorHora:C}/hora" +
                                       (_veiculoAtual.TaxaAdicional > 0 ? $"  +  taxa {_veiculoAtual.TaxaAdicional:C}" : "");

                switch (_veiculoAtual.Tipo)
                {
                    case Enums.TipoVeiculo.Moto: pnlTipoBadge.BackColor = Color.FromArgb(30, 144, 255); break;
                    case Enums.TipoVeiculo.Carro: pnlTipoBadge.BackColor = Color.FromArgb(46, 139, 87); break;
                    case Enums.TipoVeiculo.Caminhao: pnlTipoBadge.BackColor = Color.FromArgb(210, 105, 30); break;
                }

                pnlVeiculoInfo.Visible = true;
                txtVaga.Focus();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LimparVeiculoInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LimparVeiculoInfo();
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_veiculoAtual == null)
                    throw new InvalidOperationException("Busque um veículo antes de registrar a entrada.");

                string vaga = txtVaga.Text.Trim().ToUpper();
                if (string.IsNullOrEmpty(vaga))
                    throw new InvalidOperationException("Informe o número/código da vaga.");

                var aberto = _ticketRepo.BuscarTicketAbertoPorPlaca(_veiculoAtual.Placa);
                if (aberto != null)
                    throw new InvalidOperationException(
                        $"O veículo {_veiculoAtual.Placa} já está no estacionamento!\nTicket em aberto: {aberto.Codigo}");

                var ticket = new Ticket
                {
                    Codigo = Ticket.GerarCodigo(),
                    VeiculoId = _veiculoAtual.Id,
                    Veiculo = _veiculoAtual,
                    Vaga = vaga,
                    HoraEntrada = DateTime.Now
                };

                _ticketRepo.Inserir(ticket);

                lblTicketCodigo.Text = ticket.Codigo;
                lblTicketVaga.Text = ticket.Vaga;
                lblTicketEntrada.Text = ticket.HoraEntrada.ToString("dd/MM/yyyy  HH:mm:ss");
                lblTicketVeiculo.Text = $"{_veiculoAtual.Placa}  —  {_veiculoAtual.Modelo}";
                pnlComprovante.Visible = true;
                btnRegistrar.Enabled = false;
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

        private void btnNovaEntrada_Click(object sender, EventArgs e) => Limpar();

        private void btnFechar_Click(object sender, EventArgs e) => this.Close();

        private void txtPlaca_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnBuscar_Click(sender, e);
        }

        private void Limpar()
        {
            txtPlaca.Clear();
            txtVaga.Clear();
            _veiculoAtual = null;
            pnlVeiculoInfo.Visible = false;
            pnlComprovante.Visible = false;
            btnRegistrar.Enabled = true;
            txtPlaca.Focus();
        }

        private void LimparVeiculoInfo()
        {
            _veiculoAtual = null;
            pnlVeiculoInfo.Visible = false;
        }
    }
}
