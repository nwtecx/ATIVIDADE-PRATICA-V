namespace Estacionamento.Forms
{
    partial class FormSaida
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
            this.lblBusca = new System.Windows.Forms.Label();
            this.txtBusca = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.pnlTicketInfo = new System.Windows.Forms.Panel();
            this.tblTicket = new System.Windows.Forms.TableLayoutPanel();
            this.lblLCodigo = new System.Windows.Forms.Label();
            this.lblInfoCodigo = new System.Windows.Forms.Label();
            this.lblLVeiculo = new System.Windows.Forms.Label();
            this.lblInfoVeiculo = new System.Windows.Forms.Label();
            this.lblLVaga = new System.Windows.Forms.Label();
            this.lblInfoVaga = new System.Windows.Forms.Label();
            this.lblLEntrada = new System.Windows.Forms.Label();
            this.lblInfoEntrada = new System.Windows.Forms.Label();
            this.lblLPermanencia = new System.Windows.Forms.Label();
            this.lblInfoPermanencia = new System.Windows.Forms.Label();
            this.lblLValor = new System.Windows.Forms.Label();
            this.lblInfoValor = new System.Windows.Forms.Label();
            this.grpPagamento = new System.Windows.Forms.GroupBox();
            this.lblTipoPag = new System.Windows.Forms.Label();
            this.cmbTipoPagamento = new System.Windows.Forms.ComboBox();
            this.lblValorEntregue = new System.Windows.Forms.Label();
            this.txtValorEntregue = new System.Windows.Forms.TextBox();
            this.lblTrocoLabel = new System.Windows.Forms.Label();
            this.pnlComprovante = new System.Windows.Forms.Panel();
            this.lblCpvTitulo = new System.Windows.Forms.Label();
            this.tblCpv = new System.Windows.Forms.TableLayoutPanel();
            this.lblCpvLCodigo = new System.Windows.Forms.Label();
            this.lblCpvCodigo = new System.Windows.Forms.Label();
            this.lblCpvLVeiculo = new System.Windows.Forms.Label();
            this.lblCpvVeiculo = new System.Windows.Forms.Label();
            this.lblCpvLEntrada = new System.Windows.Forms.Label();
            this.lblCpvEntrada = new System.Windows.Forms.Label();
            this.lblCpvLSaida = new System.Windows.Forms.Label();
            this.lblCpvSaida = new System.Windows.Forms.Label();
            this.lblCpvLPerm = new System.Windows.Forms.Label();
            this.lblCpvPermanencia = new System.Windows.Forms.Label();
            this.lblCpvLValor = new System.Windows.Forms.Label();
            this.lblCpvValor = new System.Windows.Forms.Label();
            this.lblCpvLForma = new System.Windows.Forms.Label();
            this.lblCpvForma = new System.Windows.Forms.Label();
            this.lblCpvLTroco = new System.Windows.Forms.Label();
            this.lblCpvTroco = new System.Windows.Forms.Label();
            this.btnNovaBusca = new System.Windows.Forms.Button();
            this.pnlBotoes = new System.Windows.Forms.Panel();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.grpBusca.SuspendLayout();
            this.pnlTicketInfo.SuspendLayout();
            this.tblTicket.SuspendLayout();
            this.grpPagamento.SuspendLayout();
            this.pnlComprovante.SuspendLayout();
            this.tblCpv.SuspendLayout();
            this.pnlBotoes.SuspendLayout();
            this.SuspendLayout();

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(180, 30, 30);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(620, 70);
            this.pnlHeader.TabIndex = 0;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(15, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "\uD83D\uDD34  Registrar Sa\u00edda / Pagamento";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(255, 200, 200);
            this.lblSubtitulo.Location = new System.Drawing.Point(17, 42);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Informe a placa ou c\u00f3digo do ticket para registrar a sa\u00edda e efetuar o pagamento";

            this.grpBusca.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpBusca.ForeColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.grpBusca.Location = new System.Drawing.Point(15, 85);
            this.grpBusca.Name = "grpBusca";
            this.grpBusca.Size = new System.Drawing.Size(590, 75);
            this.grpBusca.TabIndex = 1;
            this.grpBusca.Text = "  Buscar Ticket";
            this.grpBusca.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblBusca, this.txtBusca, this.btnBuscar });

            this.lblBusca.AutoSize = true;
            this.lblBusca.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBusca.Location = new System.Drawing.Point(15, 35);
            this.lblBusca.Name = "lblBusca";
            this.lblBusca.TabIndex = 0;
            this.lblBusca.Text = "Placa ou C\u00f3digo do Ticket:";

            this.txtBusca.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBusca.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtBusca.Location = new System.Drawing.Point(195, 31);
            this.txtBusca.Name = "txtBusca";
            this.txtBusca.Size = new System.Drawing.Size(200, 27);
            this.txtBusca.TabIndex = 1;
            this.txtBusca.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBusca_KeyDown);

            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.Location = new System.Drawing.Point(408, 30);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(110, 29);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "\uD83D\uDD0D  Buscar";
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            this.pnlTicketInfo.BackColor = System.Drawing.Color.FromArgb(240, 244, 255);
            this.pnlTicketInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTicketInfo.Location = new System.Drawing.Point(15, 175);
            this.pnlTicketInfo.Name = "pnlTicketInfo";
            this.pnlTicketInfo.Size = new System.Drawing.Size(590, 175);
            this.pnlTicketInfo.TabIndex = 2;
            this.pnlTicketInfo.Visible = false;
            this.pnlTicketInfo.Controls.Add(this.tblTicket);

            this.tblTicket.ColumnCount = 4;
            this.tblTicket.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tblTicket.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblTicket.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tblTicket.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblTicket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblTicket.Name = "tblTicket";
            this.tblTicket.RowCount = 3;
            this.tblTicket.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tblTicket.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tblTicket.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tblTicket.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.tblTicket.TabIndex = 0;

            this.lblLCodigo.AutoSize = false;
            this.lblLCodigo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLCodigo.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLCodigo.ForeColor = System.Drawing.Color.FromArgb(100, 100, 140);
            this.lblLCodigo.Name = "lblLCodigo";
            this.lblLCodigo.Text = "C\u00d3DIGO";
            this.lblLCodigo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblInfoCodigo.AutoSize = false;
            this.lblInfoCodigo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInfoCodigo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInfoCodigo.ForeColor = System.Drawing.Color.FromArgb(20, 20, 60);
            this.lblInfoCodigo.Name = "lblInfoCodigo";
            this.lblInfoCodigo.Text = "\u2014";
            this.lblInfoCodigo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblLVeiculo.AutoSize = false;
            this.lblLVeiculo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLVeiculo.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLVeiculo.ForeColor = System.Drawing.Color.FromArgb(100, 100, 140);
            this.lblLVeiculo.Name = "lblLVeiculo";
            this.lblLVeiculo.Text = "VE\u00cdCULO";
            this.lblLVeiculo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblInfoVeiculo.AutoSize = false;
            this.lblInfoVeiculo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInfoVeiculo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInfoVeiculo.ForeColor = System.Drawing.Color.FromArgb(20, 20, 60);
            this.lblInfoVeiculo.Name = "lblInfoVeiculo";
            this.lblInfoVeiculo.Text = "\u2014";
            this.lblInfoVeiculo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblLVaga.AutoSize = false;
            this.lblLVaga.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLVaga.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLVaga.ForeColor = System.Drawing.Color.FromArgb(100, 100, 140);
            this.lblLVaga.Name = "lblLVaga";
            this.lblLVaga.Text = "VAGA";
            this.lblLVaga.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblInfoVaga.AutoSize = false;
            this.lblInfoVaga.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInfoVaga.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInfoVaga.ForeColor = System.Drawing.Color.FromArgb(20, 20, 60);
            this.lblInfoVaga.Name = "lblInfoVaga";
            this.lblInfoVaga.Text = "\u2014";
            this.lblInfoVaga.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblLEntrada.AutoSize = false;
            this.lblLEntrada.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLEntrada.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLEntrada.ForeColor = System.Drawing.Color.FromArgb(100, 100, 140);
            this.lblLEntrada.Name = "lblLEntrada";
            this.lblLEntrada.Text = "ENTRADA";
            this.lblLEntrada.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblInfoEntrada.AutoSize = false;
            this.lblInfoEntrada.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInfoEntrada.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInfoEntrada.ForeColor = System.Drawing.Color.FromArgb(20, 20, 60);
            this.lblInfoEntrada.Name = "lblInfoEntrada";
            this.lblInfoEntrada.Text = "\u2014";
            this.lblInfoEntrada.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblLPermanencia.AutoSize = false;
            this.lblLPermanencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLPermanencia.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLPermanencia.ForeColor = System.Drawing.Color.FromArgb(100, 100, 140);
            this.lblLPermanencia.Name = "lblLPermanencia";
            this.lblLPermanencia.Text = "PERMAN\u00caNCIA";
            this.lblLPermanencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblInfoPermanencia.AutoSize = false;
            this.lblInfoPermanencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInfoPermanencia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInfoPermanencia.ForeColor = System.Drawing.Color.FromArgb(20, 20, 60);
            this.lblInfoPermanencia.Name = "lblInfoPermanencia";
            this.lblInfoPermanencia.Text = "\u2014";
            this.lblInfoPermanencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblLValor.AutoSize = false;
            this.lblLValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLValor.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLValor.ForeColor = System.Drawing.Color.FromArgb(100, 100, 140);
            this.lblLValor.Name = "lblLValor";
            this.lblLValor.Text = "VALOR TOTAL";
            this.lblLValor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblInfoValor.AutoSize = false;
            this.lblInfoValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInfoValor.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblInfoValor.ForeColor = System.Drawing.Color.FromArgb(180, 30, 30);
            this.lblInfoValor.Name = "lblInfoValor";
            this.lblInfoValor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.tblTicket.Controls.Add(this.lblLCodigo, 0, 0);
            this.tblTicket.Controls.Add(this.lblInfoCodigo, 1, 0);
            this.tblTicket.Controls.Add(this.lblLVaga, 2, 0);
            this.tblTicket.Controls.Add(this.lblInfoVaga, 3, 0);
            this.tblTicket.Controls.Add(this.lblLVeiculo, 0, 1);
            this.tblTicket.Controls.Add(this.lblInfoVeiculo, 1, 1);
            this.tblTicket.Controls.Add(this.lblLEntrada, 2, 1);
            this.tblTicket.Controls.Add(this.lblInfoEntrada, 3, 1);
            this.tblTicket.Controls.Add(this.lblLPermanencia, 0, 2);
            this.tblTicket.Controls.Add(this.lblInfoPermanencia, 1, 2);
            this.tblTicket.Controls.Add(this.lblLValor, 2, 2);
            this.tblTicket.Controls.Add(this.lblInfoValor, 3, 2);

            this.grpPagamento.Enabled = false;
            this.grpPagamento.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPagamento.ForeColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.grpPagamento.Location = new System.Drawing.Point(15, 365);
            this.grpPagamento.Name = "grpPagamento";
            this.grpPagamento.Size = new System.Drawing.Size(590, 85);
            this.grpPagamento.TabIndex = 3;
            this.grpPagamento.Text = "  Pagamento";
            this.grpPagamento.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTipoPag, this.cmbTipoPagamento, this.lblValorEntregue, this.txtValorEntregue, this.lblTrocoLabel });

            this.lblTipoPag.AutoSize = true;
            this.lblTipoPag.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipoPag.Location = new System.Drawing.Point(15, 36);
            this.lblTipoPag.Name = "lblTipoPag";
            this.lblTipoPag.TabIndex = 0;
            this.lblTipoPag.Text = "Forma de pagamento:";

            this.cmbTipoPagamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoPagamento.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbTipoPagamento.Items.AddRange(new object[] { "Dinheiro", "Cart\u00e3o" });
            this.cmbTipoPagamento.Location = new System.Drawing.Point(165, 32);
            this.cmbTipoPagamento.Name = "cmbTipoPagamento";
            this.cmbTipoPagamento.Size = new System.Drawing.Size(140, 27);
            this.cmbTipoPagamento.TabIndex = 1;
            this.cmbTipoPagamento.SelectedIndexChanged += new System.EventHandler(this.cmbTipoPagamento_SelectedIndexChanged);

            this.lblValorEntregue.AutoSize = true;
            this.lblValorEntregue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblValorEntregue.Location = new System.Drawing.Point(320, 36);
            this.lblValorEntregue.Name = "lblValorEntregue";
            this.lblValorEntregue.TabIndex = 2;
            this.lblValorEntregue.Text = "Valor entregue (R$):";

            this.txtValorEntregue.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtValorEntregue.Location = new System.Drawing.Point(455, 32);
            this.txtValorEntregue.Name = "txtValorEntregue";
            this.txtValorEntregue.Size = new System.Drawing.Size(110, 27);
            this.txtValorEntregue.TabIndex = 3;

            this.lblTrocoLabel.AutoSize = true;
            this.lblTrocoLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTrocoLabel.ForeColor = System.Drawing.Color.Gray;
            this.lblTrocoLabel.Location = new System.Drawing.Point(165, 65);
            this.lblTrocoLabel.Name = "lblTrocoLabel";
            this.lblTrocoLabel.TabIndex = 4;
            this.lblTrocoLabel.Text = "* Troco ser\u00e1 calculado automaticamente para pagamento em dinheiro";

            this.pnlComprovante.BackColor = System.Drawing.Color.FromArgb(20, 50, 20);
            this.pnlComprovante.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlComprovante.Location = new System.Drawing.Point(15, 365);
            this.pnlComprovante.Name = "pnlComprovante";
            this.pnlComprovante.Size = new System.Drawing.Size(590, 195);
            this.pnlComprovante.TabIndex = 4;
            this.pnlComprovante.Visible = false;
            this.pnlComprovante.Controls.Add(this.tblCpv);
            this.pnlComprovante.Controls.Add(this.lblCpvTitulo);
            this.pnlComprovante.Controls.Add(this.btnNovaBusca);

            this.lblCpvTitulo.AutoSize = true;
            this.lblCpvTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCpvTitulo.ForeColor = System.Drawing.Color.LightGreen;
            this.lblCpvTitulo.Location = new System.Drawing.Point(15, 10);
            this.lblCpvTitulo.Name = "lblCpvTitulo";
            this.lblCpvTitulo.TabIndex = 0;
            this.lblCpvTitulo.Text = "\u2714  Sa\u00edda e Pagamento Confirmados!";

            this.tblCpv.ColumnCount = 4;
            this.tblCpv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tblCpv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCpv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tblCpv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCpv.RowCount = 4;
            this.tblCpv.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tblCpv.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tblCpv.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tblCpv.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tblCpv.Location = new System.Drawing.Point(15, 35);
            this.tblCpv.Name = "tblCpv";
            this.tblCpv.Size = new System.Drawing.Size(560, 128);
            this.tblCpv.TabIndex = 1;

            this.lblCpvLCodigo.AutoSize = false;
            this.lblCpvLCodigo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvLCodigo.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvLCodigo.ForeColor = System.Drawing.Color.FromArgb(140, 200, 140);
            this.lblCpvLCodigo.Name = "lblCpvLCodigo";
            this.lblCpvLCodigo.Text = "C\u00d3DIGO";
            this.lblCpvLCodigo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvCodigo.AutoSize = false;
            this.lblCpvCodigo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvCodigo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvCodigo.ForeColor = System.Drawing.Color.White;
            this.lblCpvCodigo.Name = "lblCpvCodigo";
            this.lblCpvCodigo.Text = "\u2014";
            this.lblCpvCodigo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvLVeiculo.AutoSize = false;
            this.lblCpvLVeiculo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvLVeiculo.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvLVeiculo.ForeColor = System.Drawing.Color.FromArgb(140, 200, 140);
            this.lblCpvLVeiculo.Name = "lblCpvLVeiculo";
            this.lblCpvLVeiculo.Text = "VE\u00cdCULO";
            this.lblCpvLVeiculo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvVeiculo.AutoSize = false;
            this.lblCpvVeiculo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvVeiculo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvVeiculo.ForeColor = System.Drawing.Color.White;
            this.lblCpvVeiculo.Name = "lblCpvVeiculo";
            this.lblCpvVeiculo.Text = "\u2014";
            this.lblCpvVeiculo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvLEntrada.AutoSize = false;
            this.lblCpvLEntrada.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvLEntrada.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvLEntrada.ForeColor = System.Drawing.Color.FromArgb(140, 200, 140);
            this.lblCpvLEntrada.Name = "lblCpvLEntrada";
            this.lblCpvLEntrada.Text = "ENTRADA";
            this.lblCpvLEntrada.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvEntrada.AutoSize = false;
            this.lblCpvEntrada.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvEntrada.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvEntrada.ForeColor = System.Drawing.Color.White;
            this.lblCpvEntrada.Name = "lblCpvEntrada";
            this.lblCpvEntrada.Text = "\u2014";
            this.lblCpvEntrada.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvLSaida.AutoSize = false;
            this.lblCpvLSaida.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvLSaida.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvLSaida.ForeColor = System.Drawing.Color.FromArgb(140, 200, 140);
            this.lblCpvLSaida.Name = "lblCpvLSaida";
            this.lblCpvLSaida.Text = "SA\u00cdDA";
            this.lblCpvLSaida.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvSaida.AutoSize = false;
            this.lblCpvSaida.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvSaida.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvSaida.ForeColor = System.Drawing.Color.White;
            this.lblCpvSaida.Name = "lblCpvSaida";
            this.lblCpvSaida.Text = "\u2014";
            this.lblCpvSaida.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvLPerm.AutoSize = false;
            this.lblCpvLPerm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvLPerm.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvLPerm.ForeColor = System.Drawing.Color.FromArgb(140, 200, 140);
            this.lblCpvLPerm.Name = "lblCpvLPerm";
            this.lblCpvLPerm.Text = "PERMAN\u00caNCIA";
            this.lblCpvLPerm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvPermanencia.AutoSize = false;
            this.lblCpvPermanencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvPermanencia.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvPermanencia.ForeColor = System.Drawing.Color.White;
            this.lblCpvPermanencia.Name = "lblCpvPermanencia";
            this.lblCpvPermanencia.Text = "\u2014";
            this.lblCpvPermanencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvLValor.AutoSize = false;
            this.lblCpvLValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvLValor.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvLValor.ForeColor = System.Drawing.Color.FromArgb(140, 200, 140);
            this.lblCpvLValor.Name = "lblCpvLValor";
            this.lblCpvLValor.Text = "VALOR PAGO";
            this.lblCpvLValor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvValor.AutoSize = false;
            this.lblCpvValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvValor.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvValor.ForeColor = System.Drawing.Color.White;
            this.lblCpvValor.Name = "lblCpvValor";
            this.lblCpvValor.Text = "\u2014";
            this.lblCpvValor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvLForma.AutoSize = false;
            this.lblCpvLForma.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvLForma.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvLForma.ForeColor = System.Drawing.Color.FromArgb(140, 200, 140);
            this.lblCpvLForma.Name = "lblCpvLForma";
            this.lblCpvLForma.Text = "FORMA";
            this.lblCpvLForma.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvForma.AutoSize = false;
            this.lblCpvForma.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvForma.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvForma.ForeColor = System.Drawing.Color.White;
            this.lblCpvForma.Name = "lblCpvForma";
            this.lblCpvForma.Text = "\u2014";
            this.lblCpvForma.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvLTroco.AutoSize = false;
            this.lblCpvLTroco.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvLTroco.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvLTroco.ForeColor = System.Drawing.Color.FromArgb(140, 200, 140);
            this.lblCpvLTroco.Name = "lblCpvLTroco";
            this.lblCpvLTroco.Text = "TROCO";
            this.lblCpvLTroco.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblCpvTroco.AutoSize = false;
            this.lblCpvTroco.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCpvTroco.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCpvTroco.ForeColor = System.Drawing.Color.White;
            this.lblCpvTroco.Name = "lblCpvTroco";
            this.lblCpvTroco.Text = "\u2014";
            this.lblCpvTroco.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.tblCpv.Controls.Add(this.lblCpvLCodigo, 0, 0);
            this.tblCpv.Controls.Add(this.lblCpvCodigo, 1, 0);
            this.tblCpv.Controls.Add(this.lblCpvLVeiculo, 2, 0);
            this.tblCpv.Controls.Add(this.lblCpvVeiculo, 3, 0);
            this.tblCpv.Controls.Add(this.lblCpvLEntrada, 0, 1);
            this.tblCpv.Controls.Add(this.lblCpvEntrada, 1, 1);
            this.tblCpv.Controls.Add(this.lblCpvLSaida, 2, 1);
            this.tblCpv.Controls.Add(this.lblCpvSaida, 3, 1);
            this.tblCpv.Controls.Add(this.lblCpvLPerm, 0, 2);
            this.tblCpv.Controls.Add(this.lblCpvPermanencia, 1, 2);
            this.tblCpv.Controls.Add(this.lblCpvLValor, 2, 2);
            this.tblCpv.Controls.Add(this.lblCpvValor, 3, 2);
            this.tblCpv.Controls.Add(this.lblCpvLForma, 0, 3);
            this.tblCpv.Controls.Add(this.lblCpvForma, 1, 3);
            this.tblCpv.Controls.Add(this.lblCpvLTroco, 2, 3);
            this.tblCpv.Controls.Add(this.lblCpvTroco, 3, 3);

            this.btnNovaBusca.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnNovaBusca.FlatAppearance.BorderSize = 0;
            this.btnNovaBusca.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovaBusca.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNovaBusca.ForeColor = System.Drawing.Color.White;
            this.btnNovaBusca.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovaBusca.Location = new System.Drawing.Point(15, 162);
            this.btnNovaBusca.Name = "btnNovaBusca";
            this.btnNovaBusca.Size = new System.Drawing.Size(150, 28);
            this.btnNovaBusca.TabIndex = 2;
            this.btnNovaBusca.Text = "\uD83D\uDD0D  Nova Busca";
            this.btnNovaBusca.Click += new System.EventHandler(this.btnNovaBusca_Click);

            this.pnlBotoes.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.pnlBotoes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotoes.Name = "pnlBotoes";
            this.pnlBotoes.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlBotoes.Size = new System.Drawing.Size(620, 55);
            this.pnlBotoes.TabIndex = 5;
            this.pnlBotoes.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnConfirmar, this.btnFechar });

            this.btnConfirmar.BackColor = System.Drawing.Color.FromArgb(180, 30, 30);
            this.btnConfirmar.FlatAppearance.BorderSize = 0;
            this.btnConfirmar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmar.Enabled = false;
            this.btnConfirmar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirmar.ForeColor = System.Drawing.Color.White;
            this.btnConfirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmar.Location = new System.Drawing.Point(13, 10);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(220, 34);
            this.btnConfirmar.TabIndex = 0;
            this.btnConfirmar.Text = "\uD83D\uDCB3  Confirmar Sa\u00edda e Pagar";
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);

            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnFechar.FlatAppearance.BorderSize = 0;
            this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnFechar.ForeColor = System.Drawing.Color.White;
            this.btnFechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFechar.Location = new System.Drawing.Point(245, 10);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(110, 34);
            this.btnFechar.TabIndex = 1;
            this.btnFechar.Text = "\u2715  Fechar";
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(620, 625);
            this.Controls.Add(this.grpBusca);
            this.Controls.Add(this.pnlTicketInfo);
            this.Controls.Add(this.grpPagamento);
            this.Controls.Add(this.pnlComprovante);
            this.Controls.Add(this.pnlBotoes);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormSaida";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Registrar Sa\u00edda / Pagamento";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpBusca.ResumeLayout(false);
            this.grpBusca.PerformLayout();
            this.pnlTicketInfo.ResumeLayout(false);
            this.tblTicket.ResumeLayout(false);
            this.grpPagamento.ResumeLayout(false);
            this.grpPagamento.PerformLayout();
            this.pnlComprovante.ResumeLayout(false);
            this.pnlComprovante.PerformLayout();
            this.tblCpv.ResumeLayout(false);
            this.pnlBotoes.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo, lblSubtitulo;
        private System.Windows.Forms.GroupBox grpBusca;
        private System.Windows.Forms.Label lblBusca;
        private System.Windows.Forms.TextBox txtBusca;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Panel pnlTicketInfo;
        private System.Windows.Forms.TableLayoutPanel tblTicket;
        private System.Windows.Forms.Label lblLCodigo, lblInfoCodigo;
        private System.Windows.Forms.Label lblLVeiculo, lblInfoVeiculo;
        private System.Windows.Forms.Label lblLVaga, lblInfoVaga;
        private System.Windows.Forms.Label lblLEntrada, lblInfoEntrada;
        private System.Windows.Forms.Label lblLPermanencia, lblInfoPermanencia;
        private System.Windows.Forms.Label lblLValor, lblInfoValor;
        private System.Windows.Forms.GroupBox grpPagamento;
        private System.Windows.Forms.Label lblTipoPag;
        private System.Windows.Forms.ComboBox cmbTipoPagamento;
        private System.Windows.Forms.Label lblValorEntregue;
        private System.Windows.Forms.TextBox txtValorEntregue;
        private System.Windows.Forms.Label lblTrocoLabel;
        private System.Windows.Forms.Panel pnlComprovante;
        private System.Windows.Forms.Label lblCpvTitulo;
        private System.Windows.Forms.TableLayoutPanel tblCpv;
        private System.Windows.Forms.Label lblCpvLCodigo, lblCpvCodigo;
        private System.Windows.Forms.Label lblCpvLVeiculo, lblCpvVeiculo;
        private System.Windows.Forms.Label lblCpvLEntrada, lblCpvEntrada;
        private System.Windows.Forms.Label lblCpvLSaida, lblCpvSaida;
        private System.Windows.Forms.Label lblCpvLPerm, lblCpvPermanencia;
        private System.Windows.Forms.Label lblCpvLValor, lblCpvValor;
        private System.Windows.Forms.Label lblCpvLForma, lblCpvForma;
        private System.Windows.Forms.Label lblCpvLTroco, lblCpvTroco;
        private System.Windows.Forms.Button btnNovaBusca;
        private System.Windows.Forms.Panel pnlBotoes;
        private System.Windows.Forms.Button btnConfirmar, btnFechar;
    }
}
