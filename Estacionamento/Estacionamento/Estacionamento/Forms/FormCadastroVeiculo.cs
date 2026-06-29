using Estacionamento.Enums;
using Estacionamento.Models;
using Estacionamento.Repositories;
using System;
using System.Windows.Forms;

namespace Estacionamento.Forms
{
    public partial class FormCadastroVeiculo : Form
    {
        private readonly VeiculoRepository _repo = new VeiculoRepository();

        public FormCadastroVeiculo()
        {
            InitializeComponent();
            cmbTipo.DataSource = Enum.GetValues(typeof(TipoVeiculo));
            cmbTipo.SelectedIndex = 0;
            AtualizarPainelTarifa();
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
            => AtualizarPainelTarifa();

        private void AtualizarPainelTarifa()
        {
            switch ((TipoVeiculo)cmbTipo.SelectedItem)
            {
                case TipoVeiculo.Carro:
                    lblTarifaInfo.Text = "R$ 10,00 / hora  —  sem taxa adicional";
                    pnlTarifaIndicador.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
                    break;
                case TipoVeiculo.Moto:
                    lblTarifaInfo.Text = "R$  5,00 / hora  —  sem taxa adicional";
                    pnlTarifaIndicador.BackColor = System.Drawing.Color.FromArgb(30, 144, 255);
                    break;
                case TipoVeiculo.Caminhao:
                    lblTarifaInfo.Text = "R$ 18,00 / hora  +  taxa de carga R$ 15,00";
                    pnlTarifaIndicador.BackColor = System.Drawing.Color.FromArgb(210, 105, 30);
                    break;
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                Validar();

                var tipo = (TipoVeiculo)cmbTipo.SelectedItem;
                Veiculo v;
                switch (tipo)
                {
                    case TipoVeiculo.Carro: v = new Carro(); break;
                    case TipoVeiculo.Moto: v = new Moto(); break;
                    case TipoVeiculo.Caminhao: v = new Caminhao(); break;
                    default: throw new InvalidOperationException("Tipo inválido.");
                }
                v.Placa = txtPlaca.Text.Trim().ToUpper();
                v.Modelo = txtModelo.Text.Trim();
                v.Cor = txtCor.Text.Trim();

                if (_repo.BuscarPorPlaca(v.Placa) != null)
                    throw new InvalidOperationException($"Já existe um veículo cadastrado com a placa {v.Placa}.");

                _repo.Inserir(v);

                MessageBox.Show(
                    $"Veículo cadastrado com sucesso!\n\nID: {v.Id}\nPlaca: {v.Placa}\nModelo: {v.Modelo}",
                    "Cadastro Realizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Limpar();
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

        private void btnLimpar_Click(object sender, EventArgs e) => Limpar();

        private void btnFechar_Click(object sender, EventArgs e) => this.Close();

        private void Validar()
        {
            if (string.IsNullOrWhiteSpace(txtPlaca.Text))
                throw new InvalidOperationException("Informe a placa do veículo.");
            if (txtPlaca.Text.Trim().Length < 7)
                throw new InvalidOperationException("A placa deve ter no mínimo 7 caracteres.");
            if (string.IsNullOrWhiteSpace(txtModelo.Text))
                throw new InvalidOperationException("Informe o modelo do veículo.");
            if (string.IsNullOrWhiteSpace(txtCor.Text))
                throw new InvalidOperationException("Informe a cor do veículo.");
        }

        private void Limpar()
        {
            txtPlaca.Clear();
            txtModelo.Clear();
            txtCor.Clear();
            cmbTipo.SelectedIndex = 0;
            errorProvider1.Clear();
            txtPlaca.Focus();
        }

        private void txtPlaca_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaca.Text))
                errorProvider1.SetError(txtPlaca, "Placa é obrigatória");
            else
            {
                errorProvider1.SetError(txtPlaca, "");
                txtPlaca.Text = txtPlaca.Text.ToUpper();
            }
        }
    }
}
