namespace Estacionamento.Forms
{
    partial class FormTicketsAtivos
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader    = new System.Windows.Forms.Panel();
            this.lblTitulo    = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.pnlBotoes    = new System.Windows.Forms.Panel();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.btnFechar    = new System.Windows.Forms.Button();
            this.lblTotal     = new System.Windows.Forms.Label();
            this.dgvTickets   = new System.Windows.Forms.DataGridView();
            this.colCodigo    = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlaca     = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModelo    = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVaga      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEntrada   = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPerm      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrevisao  = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlHeader.SuspendLayout();
            this.pnlBotoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 100, 30);
            this.pnlHeader.Controls.Add(this.lblSubtitulo); this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top; this.pnlHeader.Size = new System.Drawing.Size(960, 65);

            this.lblTitulo.AutoSize = true; this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White; this.lblTitulo.Location = new System.Drawing.Point(15, 8);
            this.lblTitulo.Text = "🅿  Tickets Ativos — Veículos no Estacionamento";

            this.lblSubtitulo.AutoSize = true; this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(200, 255, 200); this.lblSubtitulo.Location = new System.Drawing.Point(17, 38);
            this.lblSubtitulo.Text = "Veículos com ticket aberto e previsão de cobrança em tempo real";

            this.dgvTickets.AllowUserToAddRows = false; this.dgvTickets.AllowUserToDeleteRows = false;
            this.dgvTickets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTickets.BackgroundColor = System.Drawing.Color.White; this.dgvTickets.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTickets.ReadOnly = true; this.dgvTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTickets.MultiSelect = false; this.dgvTickets.RowHeadersVisible = false;
            this.dgvTickets.GridColor = System.Drawing.Color.FromArgb(220, 220, 230);
            this.dgvTickets.Location = new System.Drawing.Point(15, 78); this.dgvTickets.Size = new System.Drawing.Size(930, 430);
            headerStyle.BackColor = System.Drawing.Color.FromArgb(30, 100, 30); headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvTickets.ColumnHeadersDefaultCellStyle = headerStyle; this.dgvTickets.ColumnHeadersHeight = 36;
            this.dgvTickets.RowTemplate.Height = 30; this.dgvTickets.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvTickets.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 255, 235);

            this.colCodigo.Name  = "colCodigo";  this.colCodigo.HeaderText  = "Código";       this.colCodigo.FillWeight  = 130F;
            this.colPlaca.Name   = "colPlaca";   this.colPlaca.HeaderText   = "Placa";         this.colPlaca.FillWeight   = 80F;
            this.colModelo.Name  = "colModelo";  this.colModelo.HeaderText  = "Modelo";        this.colModelo.FillWeight  = 150F;
            this.colTipo.Name    = "colTipo";    this.colTipo.HeaderText    = "Tipo";          this.colTipo.FillWeight    = 70F;
            this.colVaga.Name    = "colVaga";    this.colVaga.HeaderText    = "Vaga";          this.colVaga.FillWeight    = 60F;
            this.colEntrada.Name = "colEntrada"; this.colEntrada.HeaderText = "Entrada";       this.colEntrada.FillWeight = 80F;
            this.colPerm.Name    = "colPerm";    this.colPerm.HeaderText    = "Permanência";   this.colPerm.FillWeight    = 90F;
            this.colPrevisao.Name= "colPrev";    this.colPrevisao.HeaderText= "Previsão (R$)"; this.colPrevisao.FillWeight= 90F;
            this.dgvTickets.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colCodigo, this.colPlaca, this.colModelo, this.colTipo,
                this.colVaga, this.colEntrada, this.colPerm, this.colPrevisao });

            this.pnlBotoes.BackColor = System.Drawing.Color.FromArgb(245, 246, 250); this.pnlBotoes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBotoes.Dock = System.Windows.Forms.DockStyle.Bottom; this.pnlBotoes.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlBotoes.Size = new System.Drawing.Size(960, 55); this.pnlBotoes.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnAtualizar, this.btnFechar, this.lblTotal });

            this.btnAtualizar.BackColor = System.Drawing.Color.FromArgb(30, 100, 30); this.btnAtualizar.FlatAppearance.BorderSize = 0; this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold); this.btnAtualizar.ForeColor = System.Drawing.Color.White; this.btnAtualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAtualizar.Location = new System.Drawing.Point(13, 10); this.btnAtualizar.Size = new System.Drawing.Size(130, 34); this.btnAtualizar.Text = "↻  Atualizar";
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);

            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(108, 117, 125); this.btnFechar.FlatAppearance.BorderSize = 0; this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.btnFechar.ForeColor = System.Drawing.Color.White; this.btnFechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFechar.Location = new System.Drawing.Point(155, 10); this.btnFechar.Size = new System.Drawing.Size(110, 34); this.btnFechar.Text = "✕  Fechar";
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            this.lblTotal.AutoSize = true; this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(30, 100, 30); this.lblTotal.Location = new System.Drawing.Point(290, 20);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White; this.ClientSize = new System.Drawing.Size(960, 580);
            this.Controls.Add(this.dgvTickets); this.Controls.Add(this.pnlBotoes); this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F); this.Name = "FormTicketsAtivos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; this.Text = "Tickets Ativos";

            this.pnlHeader.ResumeLayout(false); this.pnlHeader.PerformLayout();
            this.pnlBotoes.ResumeLayout(false); this.pnlBotoes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo, lblSubtitulo;
        private System.Windows.Forms.DataGridView dgvTickets;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo, colPlaca, colModelo, colTipo, colVaga, colEntrada, colPerm, colPrevisao;
        private System.Windows.Forms.Panel pnlBotoes;
        private System.Windows.Forms.Button btnAtualizar, btnFechar;
        private System.Windows.Forms.Label lblTotal;
    }
}
