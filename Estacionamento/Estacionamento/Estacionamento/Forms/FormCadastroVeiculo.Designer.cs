namespace Estacionamento.Forms
{
    partial class FormCadastroVeiculo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.grpDados = new System.Windows.Forms.GroupBox();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.txtPlaca = new System.Windows.Forms.TextBox();
            this.lblModelo = new System.Windows.Forms.Label();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.lblCor = new System.Windows.Forms.Label();
            this.txtCor = new System.Windows.Forms.TextBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.grpTarifa = new System.Windows.Forms.GroupBox();
            this.pnlTarifaIndicador = new System.Windows.Forms.Panel();
            this.lblTarifaInfo = new System.Windows.Forms.Label();
            this.lblTarifaLabel = new System.Windows.Forms.Label();
            this.pnlBotoes = new System.Windows.Forms.Panel();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);

            this.pnlHeader.SuspendLayout();
            this.grpDados.SuspendLayout();
            this.grpTarifa.SuspendLayout();
            this.pnlBotoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(520, 70);
            this.pnlHeader.TabIndex = 0;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(15, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "➕  Cadastrar Veículo";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(180, 180, 220);
            this.lblSubtitulo.Location = new System.Drawing.Point(17, 42);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Preencha os dados do veículo a ser cadastrado no sistema";

            this.grpDados.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDados.ForeColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.grpDados.Location = new System.Drawing.Point(15, 88);
            this.grpDados.Name = "grpDados";
            this.grpDados.Size = new System.Drawing.Size(490, 220);
            this.grpDados.TabIndex = 1;
            this.grpDados.Text = "  Dados do Veículo";
            this.grpDados.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPlaca, this.txtPlaca, this.lblModelo, this.txtModelo,
                this.lblCor, this.txtCor, this.lblTipo, this.cmbTipo });

            System.Drawing.Font labelFont = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            System.Drawing.Font inputFont = new System.Drawing.Font("Segoe UI", 10F);

            this.lblPlaca.AutoSize = true; this.lblPlaca.Font = labelFont; this.lblPlaca.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblPlaca.Location = new System.Drawing.Point(15, 38); this.lblPlaca.Text = "Placa *";
            this.txtPlaca.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPlaca.Font = inputFont; this.txtPlaca.Location = new System.Drawing.Point(130, 35);
            this.txtPlaca.MaxLength = 10; this.txtPlaca.Name = "txtPlaca"; this.txtPlaca.Size = new System.Drawing.Size(160, 26);
            this.txtPlaca.Leave += new System.EventHandler(this.txtPlaca_Leave);

            this.lblModelo.AutoSize = true; this.lblModelo.Font = labelFont; this.lblModelo.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblModelo.Location = new System.Drawing.Point(15, 85); this.lblModelo.Text = "Modelo *";
            this.txtModelo.Font = inputFont; this.txtModelo.Location = new System.Drawing.Point(130, 82);
            this.txtModelo.MaxLength = 100; this.txtModelo.Name = "txtModelo"; this.txtModelo.Size = new System.Drawing.Size(330, 26);

            this.lblCor.AutoSize = true; this.lblCor.Font = labelFont; this.lblCor.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblCor.Location = new System.Drawing.Point(15, 132); this.lblCor.Text = "Cor *";
            this.txtCor.Font = inputFont; this.txtCor.Location = new System.Drawing.Point(130, 129);
            this.txtCor.MaxLength = 50; this.txtCor.Name = "txtCor"; this.txtCor.Size = new System.Drawing.Size(200, 26);

            this.lblTipo.AutoSize = true; this.lblTipo.Font = labelFont; this.lblTipo.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblTipo.Location = new System.Drawing.Point(15, 178); this.lblTipo.Text = "Tipo *";
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.Font = inputFont; this.cmbTipo.Location = new System.Drawing.Point(130, 175);
            this.cmbTipo.Name = "cmbTipo"; this.cmbTipo.Size = new System.Drawing.Size(180, 27);
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);

            this.grpTarifa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpTarifa.ForeColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.grpTarifa.Location = new System.Drawing.Point(15, 325);
            this.grpTarifa.Name = "grpTarifa";
            this.grpTarifa.Size = new System.Drawing.Size(490, 70);
            this.grpTarifa.TabIndex = 2;
            this.grpTarifa.Text = "  Tarifa do Tipo Selecionado";
            this.grpTarifa.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.pnlTarifaIndicador, this.lblTarifaLabel, this.lblTarifaInfo });

            this.pnlTarifaIndicador.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.pnlTarifaIndicador.Location = new System.Drawing.Point(15, 28);
            this.pnlTarifaIndicador.Name = "pnlTarifaIndicador";
            this.pnlTarifaIndicador.Size = new System.Drawing.Size(8, 30);

            this.lblTarifaLabel.AutoSize = true;
            this.lblTarifaLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTarifaLabel.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblTarifaLabel.Location = new System.Drawing.Point(32, 28);
            this.lblTarifaLabel.Text = "Cobrança:";

            this.lblTarifaInfo.AutoSize = true;
            this.lblTarifaInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTarifaInfo.ForeColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.lblTarifaInfo.Location = new System.Drawing.Point(100, 28);
            this.lblTarifaInfo.Name = "lblTarifaInfo";
            this.lblTarifaInfo.Text = "R$ 10,00 / hora  —  sem taxa adicional";

            this.pnlBotoes.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.pnlBotoes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBotoes.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnSalvar, this.btnLimpar, this.btnFechar });
            this.pnlBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotoes.Location = new System.Drawing.Point(0, 418);
            this.pnlBotoes.Name = "pnlBotoes";
            this.pnlBotoes.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlBotoes.Size = new System.Drawing.Size(520, 55);
            this.pnlBotoes.TabIndex = 3;

            this.btnSalvar.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnSalvar.FlatAppearance.BorderSize = 0;
            this.btnSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSalvar.ForeColor = System.Drawing.Color.White;
            this.btnSalvar.Location = new System.Drawing.Point(13, 10);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(140, 34);
            this.btnSalvar.Text = "✔  Salvar";
            this.btnSalvar.UseVisualStyleBackColor = false;
            this.btnSalvar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);

            this.btnLimpar.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnLimpar.FlatAppearance.BorderSize = 0;
            this.btnLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLimpar.ForeColor = System.Drawing.Color.White;
            this.btnLimpar.Location = new System.Drawing.Point(165, 10);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(120, 34);
            this.btnLimpar.Text = "↺  Limpar";
            this.btnLimpar.UseVisualStyleBackColor = false;
            this.btnLimpar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);

            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnFechar.FlatAppearance.BorderSize = 0;
            this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnFechar.ForeColor = System.Drawing.Color.White;
            this.btnFechar.Location = new System.Drawing.Point(295, 10);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(110, 34);
            this.btnFechar.Text = "✕  Fechar";
            this.btnFechar.UseVisualStyleBackColor = false;
            this.btnFechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(520, 473);
            this.Controls.Add(this.grpDados);
            this.Controls.Add(this.grpTarifa);
            this.Controls.Add(this.pnlBotoes);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormCadastroVeiculo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cadastrar Veículo";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpDados.ResumeLayout(false);
            this.grpDados.PerformLayout();
            this.grpTarifa.ResumeLayout(false);
            this.grpTarifa.PerformLayout();
            this.pnlBotoes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox grpDados;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.Label lblCor;
        private System.Windows.Forms.TextBox txtCor;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.GroupBox grpTarifa;
        private System.Windows.Forms.Panel pnlTarifaIndicador;
        private System.Windows.Forms.Label lblTarifaLabel;
        private System.Windows.Forms.Label lblTarifaInfo;
        private System.Windows.Forms.Panel pnlBotoes;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnFechar;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}