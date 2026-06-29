namespace Estacionamento.Forms
{
    partial class FormPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tsmiVeiculos = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiCadastrarVeiculo = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiListarVeiculos = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTickets = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiRegistrarEntrada = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiRegistrarSaida = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiTicketsAtivos = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiRelatorios = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiHistorico = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSistema = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSair = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblRelogio = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblSidebarTitulo = new System.Windows.Forms.Label();
            this.pnlSidebarBotoes = new System.Windows.Forms.Panel();
            this.btnHistorico = new System.Windows.Forms.Button();
            this.btnTicketsAtivos = new System.Windows.Forms.Button();
            this.btnSaida = new System.Windows.Forms.Button();
            this.btnEntrada = new System.Windows.Forms.Button();
            this.lblSepTickets = new System.Windows.Forms.Label();
            this.lblSepVeiculos = new System.Windows.Forms.Label();
            this.btnListarVeiculos = new System.Windows.Forms.Button();
            this.btnCadastrarVeiculo = new System.Windows.Forms.Button();
            this.tmrRelogio = new System.Windows.Forms.Timer(this.components);

            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlSidebarBotoes.SuspendLayout();
            this.SuspendLayout();

            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.menuStrip1.ForeColor = System.Drawing.Color.White;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiVeiculos, this.tsmiTickets, this.tsmiRelatorios, this.tsmiSistema });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1200, 27);
            this.menuStrip1.TabIndex = 0;

            this.tsmiVeiculos.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiCadastrarVeiculo, this.tsmiListarVeiculos });
            this.tsmiVeiculos.ForeColor = System.Drawing.Color.White;
            this.tsmiVeiculos.Name = "tsmiVeiculos";
            this.tsmiVeiculos.Size = new System.Drawing.Size(66, 23);
            this.tsmiVeiculos.Text = "&Ve\u00edculos";

            this.tsmiCadastrarVeiculo.Name = "tsmiCadastrarVeiculo";
            this.tsmiCadastrarVeiculo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.tsmiCadastrarVeiculo.Size = new System.Drawing.Size(220, 22);
            this.tsmiCadastrarVeiculo.Text = "&Cadastrar Ve\u00edculo\tCtrl+N";
            this.tsmiCadastrarVeiculo.Click += new System.EventHandler(this.tsmiCadastrarVeiculo_Click);

            this.tsmiListarVeiculos.Name = "tsmiListarVeiculos";
            this.tsmiListarVeiculos.Size = new System.Drawing.Size(220, 22);
            this.tsmiListarVeiculos.Text = "&Listar Ve\u00edculos";
            this.tsmiListarVeiculos.Click += new System.EventHandler(this.tsmiListarVeiculos_Click);

            this.tsmiTickets.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiRegistrarEntrada, this.tsmiRegistrarSaida, this.toolStripSeparator1, this.tsmiTicketsAtivos });
            this.tsmiTickets.ForeColor = System.Drawing.Color.White;
            this.tsmiTickets.Name = "tsmiTickets";
            this.tsmiTickets.Size = new System.Drawing.Size(57, 23);
            this.tsmiTickets.Text = "&Tickets";

            this.tsmiRegistrarEntrada.Name = "tsmiRegistrarEntrada";
            this.tsmiRegistrarEntrada.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.tsmiRegistrarEntrada.Size = new System.Drawing.Size(260, 22);
            this.tsmiRegistrarEntrada.Text = "Registrar &Entrada\tCtrl+E";
            this.tsmiRegistrarEntrada.Click += new System.EventHandler(this.tsmiRegistrarEntrada_Click);

            this.tsmiRegistrarSaida.Name = "tsmiRegistrarSaida";
            this.tsmiRegistrarSaida.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.tsmiRegistrarSaida.Size = new System.Drawing.Size(260, 22);
            this.tsmiRegistrarSaida.Text = "Registrar &Sa\u00edda / Pagamento\tCtrl+S";
            this.tsmiRegistrarSaida.Click += new System.EventHandler(this.tsmiRegistrarSaida_Click);

            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(257, 6);

            this.tsmiTicketsAtivos.Name = "tsmiTicketsAtivos";
            this.tsmiTicketsAtivos.Size = new System.Drawing.Size(260, 22);
            this.tsmiTicketsAtivos.Text = "Tickets &Ativos";
            this.tsmiTicketsAtivos.Click += new System.EventHandler(this.tsmiTicketsAtivos_Click);

            this.tsmiRelatorios.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.tsmiHistorico });
            this.tsmiRelatorios.ForeColor = System.Drawing.Color.White;
            this.tsmiRelatorios.Name = "tsmiRelatorios";
            this.tsmiRelatorios.Size = new System.Drawing.Size(77, 23);
            this.tsmiRelatorios.Text = "&Relat\u00f3rios";

            this.tsmiHistorico.Name = "tsmiHistorico";
            this.tsmiHistorico.Size = new System.Drawing.Size(190, 22);
            this.tsmiHistorico.Text = "&Hist\u00f3rico Completo";
            this.tsmiHistorico.Click += new System.EventHandler(this.tsmiHistorico_Click);

            this.tsmiSistema.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.tsmiSair });
            this.tsmiSistema.ForeColor = System.Drawing.Color.White;
            this.tsmiSistema.Name = "tsmiSistema";
            this.tsmiSistema.Size = new System.Drawing.Size(60, 23);
            this.tsmiSistema.Text = "&Sistema";

            this.tsmiSair.Name = "tsmiSair";
            this.tsmiSair.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.tsmiSair.Size = new System.Drawing.Size(155, 22);
            this.tsmiSair.Text = "Sa&ir";
            this.tsmiSair.Click += new System.EventHandler(this.tsmiSair_Click);

            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.statusStrip1.ForeColor = System.Drawing.Color.White;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblStatus, this.toolStripStatusLabel1, this.lblRelogio });
            this.statusStrip1.Location = new System.Drawing.Point(0, 718);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip1.TabIndex = 1;

            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(42, 17);
            this.lblStatus.Text = "Pronto";
            this.lblStatus.Spring = false;

            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(1050, 17);
            this.toolStripStatusLabel1.Spring = true;

            this.lblRelogio.Name = "lblRelogio";
            this.lblRelogio.Size = new System.Drawing.Size(100, 17);
            this.lblRelogio.Text = "00/00/0000  00:00:00";
            this.lblRelogio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 40, 22);
            this.pnlSidebar.Controls.Add(this.pnlSidebarBotoes);
            this.pnlSidebar.Controls.Add(this.lblSidebarTitulo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 27);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(200, 691);
            this.pnlSidebar.TabIndex = 2;

            this.lblSidebarTitulo.BackColor = System.Drawing.Color.FromArgb(10, 28, 15);
            this.lblSidebarTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSidebarTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSidebarTitulo.ForeColor = System.Drawing.Color.White;
            this.lblSidebarTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblSidebarTitulo.Name = "lblSidebarTitulo";
            this.lblSidebarTitulo.Padding = new System.Windows.Forms.Padding(0, 15, 0, 15);
            this.lblSidebarTitulo.Size = new System.Drawing.Size(200, 65);
            this.lblSidebarTitulo.TabIndex = 0;
            this.lblSidebarTitulo.Text = "\  Parking";
            this.lblSidebarTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlSidebarBotoes.BackColor = System.Drawing.Color.Transparent;
            this.pnlSidebarBotoes.Controls.Add(this.btnHistorico);
            this.pnlSidebarBotoes.Controls.Add(this.btnTicketsAtivos);
            this.pnlSidebarBotoes.Controls.Add(this.btnSaida);
            this.pnlSidebarBotoes.Controls.Add(this.btnEntrada);
            this.pnlSidebarBotoes.Controls.Add(this.lblSepTickets);
            this.pnlSidebarBotoes.Controls.Add(this.lblSepVeiculos);
            this.pnlSidebarBotoes.Controls.Add(this.btnListarVeiculos);
            this.pnlSidebarBotoes.Controls.Add(this.btnCadastrarVeiculo);
            this.pnlSidebarBotoes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSidebarBotoes.Location = new System.Drawing.Point(0, 65);
            this.pnlSidebarBotoes.Name = "pnlSidebarBotoes";
            this.pnlSidebarBotoes.Padding = new System.Windows.Forms.Padding(10, 10, 10, 0);
            this.pnlSidebarBotoes.Size = new System.Drawing.Size(200, 626);
            this.pnlSidebarBotoes.TabIndex = 1;

            this.lblSepVeiculos.AutoSize = false;
            this.lblSepVeiculos.BackColor = System.Drawing.Color.Transparent;
            this.lblSepVeiculos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSepVeiculos.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSepVeiculos.ForeColor = System.Drawing.Color.FromArgb(100, 150, 110);
            this.lblSepVeiculos.Location = new System.Drawing.Point(10, 10);
            this.lblSepVeiculos.Name = "lblSepVeiculos";
            this.lblSepVeiculos.Padding = new System.Windows.Forms.Padding(4, 6, 0, 2);
            this.lblSepVeiculos.Size = new System.Drawing.Size(180, 22);
            this.lblSepVeiculos.Text = "VE\u00cdCULOS";

            this.lblSepTickets.AutoSize = false;
            this.lblSepTickets.BackColor = System.Drawing.Color.Transparent;
            this.lblSepTickets.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSepTickets.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSepTickets.ForeColor = System.Drawing.Color.FromArgb(100, 150, 110);
            this.lblSepTickets.Name = "lblSepTickets";
            this.lblSepTickets.Padding = new System.Windows.Forms.Padding(4, 6, 0, 2);
            this.lblSepTickets.Size = new System.Drawing.Size(180, 22);
            this.lblSepTickets.Text = "TICKETS & RELAT\u00d3RIOS";

            this.btnCadastrarVeiculo.AutoSize = false;
            this.btnCadastrarVeiculo.BackColor = System.Drawing.Color.FromArgb(30, 80, 45);
            this.btnCadastrarVeiculo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(60, 60, 100);
            this.btnCadastrarVeiculo.FlatAppearance.BorderSize = 0;
            this.btnCadastrarVeiculo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50, 140, 70);
            this.btnCadastrarVeiculo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCadastrarVeiculo.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCadastrarVeiculo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCadastrarVeiculo.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnCadastrarVeiculo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCadastrarVeiculo.Size = new System.Drawing.Size(180, 38);
            this.btnCadastrarVeiculo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCadastrarVeiculo.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnCadastrarVeiculo.Text = "  \u2795  Cadastrar Ve\u00edculo";
            this.btnCadastrarVeiculo.Name = "btnCadastrarVeiculo";
            this.btnCadastrarVeiculo.TabIndex = 0;
            this.btnCadastrarVeiculo.Click += new System.EventHandler(this.btnCadastrarVeiculo_Click);

            this.btnListarVeiculos.AutoSize = false;
            this.btnListarVeiculos.BackColor = System.Drawing.Color.FromArgb(30, 80, 45);
            this.btnListarVeiculos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(60, 60, 100);
            this.btnListarVeiculos.FlatAppearance.BorderSize = 0;
            this.btnListarVeiculos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50, 140, 70);
            this.btnListarVeiculos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListarVeiculos.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnListarVeiculos.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnListarVeiculos.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnListarVeiculos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListarVeiculos.Size = new System.Drawing.Size(180, 38);
            this.btnListarVeiculos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListarVeiculos.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnListarVeiculos.Text = "  \  Listar Ve\u00edculos";
            this.btnListarVeiculos.Name = "btnListarVeiculos";
            this.btnListarVeiculos.TabIndex = 1;
            this.btnListarVeiculos.Click += new System.EventHandler(this.btnListarVeiculos_Click);

            this.btnEntrada.AutoSize = false;
            this.btnEntrada.BackColor = System.Drawing.Color.FromArgb(30, 80, 45);
            this.btnEntrada.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(60, 60, 100);
            this.btnEntrada.FlatAppearance.BorderSize = 0;
            this.btnEntrada.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50, 140, 70);
            this.btnEntrada.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntrada.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnEntrada.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnEntrada.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnEntrada.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEntrada.Size = new System.Drawing.Size(180, 38);
            this.btnEntrada.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEntrada.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnEntrada.Text = "  \  Registrar Entrada";
            this.btnEntrada.Name = "btnEntrada";
            this.btnEntrada.TabIndex = 2;
            this.btnEntrada.Click += new System.EventHandler(this.btnEntrada_Click);

            this.btnSaida.AutoSize = false;
            this.btnSaida.BackColor = System.Drawing.Color.FromArgb(30, 80, 45);
            this.btnSaida.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(60, 60, 100);
            this.btnSaida.FlatAppearance.BorderSize = 0;
            this.btnSaida.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50, 140, 70);
            this.btnSaida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaida.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSaida.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnSaida.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnSaida.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaida.Size = new System.Drawing.Size(180, 38);
            this.btnSaida.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSaida.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnSaida.Text = "  \  Registrar Sa\u00edda";
            this.btnSaida.Name = "btnSaida";
            this.btnSaida.TabIndex = 3;
            this.btnSaida.Click += new System.EventHandler(this.btnSaida_Click);

            this.btnTicketsAtivos.AutoSize = false;
            this.btnTicketsAtivos.BackColor = System.Drawing.Color.FromArgb(30, 80, 45);
            this.btnTicketsAtivos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(60, 60, 100);
            this.btnTicketsAtivos.FlatAppearance.BorderSize = 0;
            this.btnTicketsAtivos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50, 140, 70);
            this.btnTicketsAtivos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTicketsAtivos.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTicketsAtivos.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnTicketsAtivos.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnTicketsAtivos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTicketsAtivos.Size = new System.Drawing.Size(180, 38);
            this.btnTicketsAtivos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTicketsAtivos.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnTicketsAtivos.Text = "  \  Tickets Ativos";
            this.btnTicketsAtivos.Name = "btnTicketsAtivos";
            this.btnTicketsAtivos.TabIndex = 4;
            this.btnTicketsAtivos.Click += new System.EventHandler(this.btnTicketsAtivos_Click);

            this.btnHistorico.AutoSize = false;
            this.btnHistorico.BackColor = System.Drawing.Color.FromArgb(30, 80, 45);
            this.btnHistorico.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(60, 60, 100);
            this.btnHistorico.FlatAppearance.BorderSize = 0;
            this.btnHistorico.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50, 140, 70);
            this.btnHistorico.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistorico.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHistorico.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnHistorico.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnHistorico.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistorico.Size = new System.Drawing.Size(180, 38);
            this.btnHistorico.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHistorico.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnHistorico.Text = "  \  Hist\u00f3rico";
            this.btnHistorico.Name = "btnHistorico";
            this.btnHistorico.TabIndex = 5;
            this.btnHistorico.Click += new System.EventHandler(this.btnHistorico_Click);

            this.pnlSidebarBotoes.Controls.SetChildIndex(this.lblSepVeiculos, 0);
            this.pnlSidebarBotoes.Controls.SetChildIndex(this.btnCadastrarVeiculo, 1);
            this.pnlSidebarBotoes.Controls.SetChildIndex(this.btnListarVeiculos, 2);
            this.pnlSidebarBotoes.Controls.SetChildIndex(this.lblSepTickets, 3);
            this.pnlSidebarBotoes.Controls.SetChildIndex(this.btnEntrada, 4);
            this.pnlSidebarBotoes.Controls.SetChildIndex(this.btnSaida, 5);
            this.pnlSidebarBotoes.Controls.SetChildIndex(this.btnTicketsAtivos, 6);
            this.pnlSidebarBotoes.Controls.SetChildIndex(this.btnHistorico, 7);

            this.tmrRelogio.Enabled = true;
            this.tmrRelogio.Interval = 1000;
            this.tmrRelogio.Tick += new System.EventHandler(this.tmrRelogio_Tick);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 248, 242);
            this.ClientSize = new System.Drawing.Size(1200, 740);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Estacionamento";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebarBotoes.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsmiVeiculos;
        private System.Windows.Forms.ToolStripMenuItem tsmiCadastrarVeiculo;
        private System.Windows.Forms.ToolStripMenuItem tsmiListarVeiculos;
        private System.Windows.Forms.ToolStripMenuItem tsmiTickets;
        private System.Windows.Forms.ToolStripMenuItem tsmiRegistrarEntrada;
        private System.Windows.Forms.ToolStripMenuItem tsmiRegistrarSaida;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem tsmiTicketsAtivos;
        private System.Windows.Forms.ToolStripMenuItem tsmiRelatorios;
        private System.Windows.Forms.ToolStripMenuItem tsmiHistorico;
        private System.Windows.Forms.ToolStripMenuItem tsmiSistema;
        private System.Windows.Forms.ToolStripMenuItem tsmiSair;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel lblRelogio;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblSidebarTitulo;
        private System.Windows.Forms.Panel pnlSidebarBotoes;
        private System.Windows.Forms.Button btnCadastrarVeiculo;
        private System.Windows.Forms.Button btnListarVeiculos;
        private System.Windows.Forms.Button btnEntrada;
        private System.Windows.Forms.Button btnSaida;
        private System.Windows.Forms.Button btnTicketsAtivos;
        private System.Windows.Forms.Button btnHistorico;
        private System.Windows.Forms.Label lblSepVeiculos;
        private System.Windows.Forms.Label lblSepTickets;
        private System.Windows.Forms.Timer tmrRelogio;
    }
}
