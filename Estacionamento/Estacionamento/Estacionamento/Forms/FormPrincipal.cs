using System;
using System.Windows.Forms;

namespace Estacionamento.Forms
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void tsmiCadastrarVeiculo_Click(object sender, EventArgs e) => AbrirFilho<FormCadastroVeiculo>();
        private void tsmiListarVeiculos_Click(object sender, EventArgs e)    => AbrirFilho<FormListaVeiculos>();
        private void tsmiRegistrarEntrada_Click(object sender, EventArgs e)  => AbrirFilho<FormEntrada>();
        private void tsmiRegistrarSaida_Click(object sender, EventArgs e)    => AbrirFilho<FormSaida>();
        private void tsmiTicketsAtivos_Click(object sender, EventArgs e)     => AbrirFilho<FormTicketsAtivos>();
        private void tsmiHistorico_Click(object sender, EventArgs e)         => AbrirFilho<FormHistorico>();

        private void tsmiSair_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja sair do sistema?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        private void btnCadastrarVeiculo_Click(object sender, EventArgs e) => AbrirFilho<FormCadastroVeiculo>();
        private void btnListarVeiculos_Click(object sender, EventArgs e)   => AbrirFilho<FormListaVeiculos>();
        private void btnEntrada_Click(object sender, EventArgs e)          => AbrirFilho<FormEntrada>();
        private void btnSaida_Click(object sender, EventArgs e)            => AbrirFilho<FormSaida>();
        private void btnTicketsAtivos_Click(object sender, EventArgs e)    => AbrirFilho<FormTicketsAtivos>();
        private void btnHistorico_Click(object sender, EventArgs e)        => AbrirFilho<FormHistorico>();

        private void AbrirFilho<T>() where T : Form, new()
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f is T)
                {
                    f.BringToFront();
                    f.Focus();
                    return;
                }
            }
            var form = new T { MdiParent = this };
            form.Show();
        }

        private void tmrRelogio_Tick(object sender, EventArgs e)
        {
            lblRelogio.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss");
        }
    }
}
