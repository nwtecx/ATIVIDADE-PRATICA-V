using Estacionamento.Repositories;
using System;
using System.Windows.Forms;

namespace Estacionamento.Forms
{
    public partial class FormListaVeiculos : Form
    {
        private readonly VeiculoRepository _repo = new VeiculoRepository();

        public FormListaVeiculos()
        {
            InitializeComponent();
            CarregarDados();
        }

        private void CarregarDados()
        {
            try
            {
                var lista = _repo.ListarTodos();
                dgvVeiculos.Rows.Clear();
                foreach (var v in lista)
                    dgvVeiculos.Rows.Add(v.Id, v.Placa, v.Modelo, v.Cor, v.Tipo.ToString(), v.CriadoEm.ToString("dd/MM/yyyy HH:mm"));
                lblTotal.Text = "Total: " + lista.Count + " veículo(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar veículos:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e) => CarregarDados();

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvVeiculos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um veículo para excluir.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = (int)dgvVeiculos.SelectedRows[0].Cells["colId"].Value;
            string placa = dgvVeiculos.SelectedRows[0].Cells["colPlaca"].Value.ToString();
            if (MessageBox.Show("Excluir o veículo " + placa + "?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _repo.Excluir(id);
                    CarregarDados();
                    MessageBox.Show("Veículo excluído com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnFechar_Click(object sender, EventArgs e) => this.Close();
    }
}
