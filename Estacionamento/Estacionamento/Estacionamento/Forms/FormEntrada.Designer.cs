namespace Estacionamento.Forms
{
    partial class FormEntrada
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.grpBusca = new System.Windows.Forms.GroupBox();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.txtPlaca = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.lblVaga = new System.Windows.Forms.Label();
            this.txtVaga = new System.Windows.Forms.TextBox();
            this.pnlVeiculoInfo = new System.Windows.Forms.Panel();
            this.pnlTipoBadge = new System.Windows.Forms.Panel();
            this.lblVeiculoNome = new System.Windows.Forms.Label();
            this.lblVeiculoCor = new System.Windows.Forms.Label();
            this.lblVeiculoTipo = new System.Windows.Forms.Label();
            this.lblVeiculoTarifa = new System.Windows.Forms.Label();
            this.pnlComprovante = new System.Windows.Forms.Panel();
            this.lblCompTitulo = new System.Windows.Forms.Label();
            this.lblCompCodLabel = new System.Windows.Forms.Label();
            this.lblTicketCodigo = new System.Windows.Forms.Label();
            this.lblCompVagaLabel = new System.Windows.Forms.Label();
            this.lblTicketVaga = new System.Windows.Forms.Label();
            this.lblCompEntLabel = new System.Windows.Forms.Label();
            this.lblTicketEntrada = new System.Windows.Forms.Label();
            this.lblCompVeiLabel = new System.Windows.Forms.Label();
            this.lblTicketVeiculo = new System.Windows.Forms.Label();
            this.btnNovaEntrada = new System.Windows.Forms.Button();
            this.pnlBotoes = new System.Windows.Forms.Panel();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.grpBusca.SuspendLayout();
            this.pnlVeiculoInfo.SuspendLayout();
            this.pnlComprovante.SuspendLayout();
            this.pnlBotoes.SuspendLayout();
            this.SuspendLayout();

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(580, 70);

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(15, 10);
            this.lblTitulo.Text = "🟢  Registrar Entrada";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(220, 255, 220);
            this.lblSubtitulo.Location = new System.Drawing.Point(17, 42);
            this.lblSubtitulo.Text = "Busque o veículo pela placa e informe a vaga para gerar o ticket";

            this.grpBusca.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpBusca.ForeColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.grpBusca.Location = new System.Drawing.Point(15, 85);
            this.grpBusca.Name = "grpBusca";
            this.grpBusca.Size = new System.Drawing.Size(550, 130);
            this.grpBusca.Text = "  Identificar Veículo";
            this.grpBusca.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPlaca, this.txtPlaca, this.btnBuscar, this.lblVaga, this.txtVaga });

            System.Drawing.Font lf = new System.Drawing.Font("Segoe UI", 9F);
            System.Drawing.Font iff = new System.Drawing.Font("Segoe UI", 10.5F);

            this.lblPlaca.AutoSize = true; this.lblPlaca.Font = lf; this.lblPlaca.Location = new System.Drawing.Point(15, 38); this.lblPlaca.Text = "Placa do veículo:";
            this.txtPlaca.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPlaca.Font = iff; this.txtPlaca.Location = new System.Drawing.Point(145, 34);
            this.txtPlaca.MaxLength = 10; this.txtPlaca.Name = "txtPlaca"; this.txtPlaca.Size = new System.Drawing.Size(160, 27);
            this.txtPlaca.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPlaca_KeyDown);

            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.btnBuscar.FlatAppearance.BorderSize = 0; this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.ForeColor = System.Drawing.Color.White; this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.Location = new System.Drawing.Point(318, 33); this.btnBuscar.Size = new System.Drawing.Size(110, 29);
            this.btnBuscar.Text = "🔍  Buscar"; this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            this.lblVaga.AutoSize = true; this.lblVaga.Font = lf; this.lblVaga.Location = new System.Drawing.Point(15, 85); this.lblVaga.Text = "Vaga:";
            this.txtVaga.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVaga.Font = iff; this.txtVaga.Location = new System.Drawing.Point(145, 81);
            this.txtVaga.MaxLength = 10; this.txtVaga.Name = "txtVaga"; this.txtVaga.Size = new System.Drawing.Size(100, 27);

            this.pnlVeiculoInfo.BackColor = System.Drawing.Color.FromArgb(235, 250, 240);
            this.pnlVeiculoInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlVeiculoInfo.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.pnlTipoBadge, this.lblVeiculoNome, this.lblVeiculoCor, this.lblVeiculoTipo, this.lblVeiculoTarifa });
            this.pnlVeiculoInfo.Location = new System.Drawing.Point(15, 228);
            this.pnlVeiculoInfo.Name = "pnlVeiculoInfo";
            this.pnlVeiculoInfo.Size = new System.Drawing.Size(550, 80);
            this.pnlVeiculoInfo.Visible = false;

            this.pnlTipoBadge.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.pnlTipoBadge.Location = new System.Drawing.Point(0, 0);
            this.pnlTipoBadge.Size = new System.Drawing.Size(8, 80);

            this.lblVeiculoNome.AutoSize = true; this.lblVeiculoNome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblVeiculoNome.ForeColor = System.Drawing.Color.FromArgb(20, 80, 40); this.lblVeiculoNome.Location = new System.Drawing.Point(18, 10); this.lblVeiculoNome.Text = "—";
            this.lblVeiculoCor.AutoSize = true; this.lblVeiculoCor.Font = lf; this.lblVeiculoCor.ForeColor = System.Drawing.Color.FromArgb(60, 80, 60); this.lblVeiculoCor.Location = new System.Drawing.Point(18, 36);
            this.lblVeiculoTipo.AutoSize = true; this.lblVeiculoTipo.Font = lf; this.lblVeiculoTipo.ForeColor = System.Drawing.Color.FromArgb(60, 80, 60); this.lblVeiculoTipo.Location = new System.Drawing.Point(150, 36);
            this.lblVeiculoTarifa.AutoSize = true; this.lblVeiculoTarifa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); this.lblVeiculoTarifa.ForeColor = System.Drawing.Color.FromArgb(30, 100, 50); this.lblVeiculoTarifa.Location = new System.Drawing.Point(18, 58);

            this.pnlComprovante.BackColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.pnlComprovante.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlComprovante.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblCompTitulo,
                this.lblCompCodLabel,  this.lblTicketCodigo,
                this.lblCompVagaLabel, this.lblTicketVaga,
                this.lblCompEntLabel,  this.lblTicketEntrada,
                this.lblCompVeiLabel,  this.lblTicketVeiculo,
                this.btnNovaEntrada });
            this.pnlComprovante.Location = new System.Drawing.Point(15, 323);
            this.pnlComprovante.Name = "pnlComprovante";
            this.pnlComprovante.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlComprovante.Size = new System.Drawing.Size(550, 185);
            this.pnlComprovante.Visible = false;

            this.lblCompTitulo.AutoSize = true; this.lblCompTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCompTitulo.ForeColor = System.Drawing.Color.LightGreen; this.lblCompTitulo.Location = new System.Drawing.Point(15, 10); this.lblCompTitulo.Text = "✔  Entrada Registrada!";

            System.Drawing.Color cLabel = System.Drawing.Color.FromArgb(160, 160, 200);
            System.Drawing.Color cValue = System.Drawing.Color.White;
            System.Drawing.Font fLabel = new System.Drawing.Font("Segoe UI", 8.5F);
            System.Drawing.Font fValue = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblCompCodLabel.AutoSize = true; this.lblCompCodLabel.Font = fLabel; this.lblCompCodLabel.ForeColor = cLabel; this.lblCompCodLabel.Location = new System.Drawing.Point(15, 42); this.lblCompCodLabel.Text = "CÓDIGO DO TICKET";
            this.lblTicketCodigo.AutoSize = true; this.lblTicketCodigo.Font = fValue; this.lblTicketCodigo.ForeColor = cValue; this.lblTicketCodigo.Location = new System.Drawing.Point(15, 58); this.lblTicketCodigo.Text = "—";
            this.lblCompVagaLabel.AutoSize = true; this.lblCompVagaLabel.Font = fLabel; this.lblCompVagaLabel.ForeColor = cLabel; this.lblCompVagaLabel.Location = new System.Drawing.Point(220, 42); this.lblCompVagaLabel.Text = "VAGA";
            this.lblTicketVaga.AutoSize = true; this.lblTicketVaga.Font = fValue; this.lblTicketVaga.ForeColor = cValue; this.lblTicketVaga.Location = new System.Drawing.Point(220, 58); this.lblTicketVaga.Text = "—";
            this.lblCompEntLabel.AutoSize = true; this.lblCompEntLabel.Font = fLabel; this.lblCompEntLabel.ForeColor = cLabel; this.lblCompEntLabel.Location = new System.Drawing.Point(15, 88); this.lblCompEntLabel.Text = "HORA DE ENTRADA";
            this.lblTicketEntrada.AutoSize = true; this.lblTicketEntrada.Font = fValue; this.lblTicketEntrada.ForeColor = cValue; this.lblTicketEntrada.Location = new System.Drawing.Point(15, 104); this.lblTicketEntrada.Text = "—";
            this.lblCompVeiLabel.AutoSize = true; this.lblCompVeiLabel.Font = fLabel; this.lblCompVeiLabel.ForeColor = cLabel; this.lblCompVeiLabel.Location = new System.Drawing.Point(220, 88); this.lblCompVeiLabel.Text = "VEÍCULO";
            this.lblTicketVeiculo.AutoSize = true; this.lblTicketVeiculo.Font = fValue; this.lblTicketVeiculo.ForeColor = cValue; this.lblTicketVeiculo.Location = new System.Drawing.Point(220, 104); this.lblTicketVeiculo.Text = "—";

            this.btnNovaEntrada.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnNovaEntrada.FlatAppearance.BorderSize = 0; this.btnNovaEntrada.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovaEntrada.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNovaEntrada.ForeColor = System.Drawing.Color.White; this.btnNovaEntrada.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovaEntrada.Location = new System.Drawing.Point(15, 148); this.btnNovaEntrada.Size = new System.Drawing.Size(160, 30);
            this.btnNovaEntrada.Text = "➕  Nova Entrada"; this.btnNovaEntrada.Click += new System.EventHandler(this.btnNovaEntrada_Click);

            this.pnlBotoes.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.pnlBotoes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotoes.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlBotoes.Size = new System.Drawing.Size(580, 55);
            this.pnlBotoes.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnRegistrar, this.btnFechar });

            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnRegistrar.FlatAppearance.BorderSize = 0; this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegistrar.ForeColor = System.Drawing.Color.White; this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.Location = new System.Drawing.Point(13, 10); this.btnRegistrar.Size = new System.Drawing.Size(200, 34);
            this.btnRegistrar.Text = "✔  Registrar Entrada"; this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);

            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnFechar.FlatAppearance.BorderSize = 0; this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnFechar.ForeColor = System.Drawing.Color.White; this.btnFechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFechar.Location = new System.Drawing.Point(225, 10); this.btnFechar.Size = new System.Drawing.Size(110, 34);
            this.btnFechar.Text = "✕  Fechar"; this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(580, 580);
            this.Controls.Add(this.grpBusca);
            this.Controls.Add(this.pnlVeiculoInfo);
            this.Controls.Add(this.pnlComprovante);
            this.Controls.Add(this.pnlBotoes);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormEntrada";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Registrar Entrada";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpBusca.ResumeLayout(false);
            this.grpBusca.PerformLayout();
            this.pnlVeiculoInfo.ResumeLayout(false);
            this.pnlVeiculoInfo.PerformLayout();
            this.pnlComprovante.ResumeLayout(false);
            this.pnlComprovante.PerformLayout();
            this.pnlBotoes.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox grpBusca;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lblVaga;
        private System.Windows.Forms.TextBox txtVaga;
        private System.Windows.Forms.Panel pnlVeiculoInfo;
        private System.Windows.Forms.Panel pnlTipoBadge;
        private System.Windows.Forms.Label lblVeiculoNome;
        private System.Windows.Forms.Label lblVeiculoCor;
        private System.Windows.Forms.Label lblVeiculoTipo;
        private System.Windows.Forms.Label lblVeiculoTarifa;
        private System.Windows.Forms.Panel pnlComprovante;
        private System.Windows.Forms.Label lblCompTitulo;
        private System.Windows.Forms.Label lblCompCodLabel;
        private System.Windows.Forms.Label lblTicketCodigo;
        private System.Windows.Forms.Label lblCompVagaLabel;
        private System.Windows.Forms.Label lblTicketVaga;
        private System.Windows.Forms.Label lblCompEntLabel;
        private System.Windows.Forms.Label lblTicketEntrada;
        private System.Windows.Forms.Label lblCompVeiLabel;
        private System.Windows.Forms.Label lblTicketVeiculo;
        private System.Windows.Forms.Button btnNovaEntrada;
        private System.Windows.Forms.Panel pnlBotoes;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnFechar;
    }
}