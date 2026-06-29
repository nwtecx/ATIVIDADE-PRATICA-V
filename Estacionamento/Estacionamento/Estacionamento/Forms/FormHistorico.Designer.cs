namespace Estacionamento.Forms
{
    partial class FormHistorico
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
            this.pnlHeader     = new System.Windows.Forms.Panel();
            this.lblTitulo     = new System.Windows.Forms.Label();
            this.lblSubtitulo  = new System.Windows.Forms.Label();
            this.pnlBotoes     = new System.Windows.Forms.Panel();
            this.btnAtualizar  = new System.Windows.Forms.Button();
            this.btnFechar     = new System.Windows.Forms.Button();
            this.lblResumo     = new System.Windows.Forms.Label();
            this.dgvHistorico  = new System.Windows.Forms.DataGridView();
            this.colCodigo     = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlaca      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModelo     = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo       = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVaga       = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEntrada    = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaida      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPerm       = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValor      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus     = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlHeader.SuspendLayout();
            this.pnlBotoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorico)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.pnlHeader.Controls.Add(this.lblSubtitulo); this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top; this.pnlHeader.Size = new System.Drawing.Size(1100, 65);

            this.lblTitulo.AutoSize = true; this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White; this.lblTitulo.Location = new System.Drawing.Point(15, 8);
            this.lblTitulo.Text = "📊  Histórico Completo de Tickets";

            this.lblSubtitulo.AutoSize = true; this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(180, 180, 220); this.lblSubtitulo.Location = new System.Drawing.Point(17, 38);
            this.lblSubtitulo.Text = "Todos os registros de entrada, saída e pagamento do sistema";

            this.dgvHistorico.AllowUserToAddRows = false; this.dgvHistorico.AllowUserToDeleteRows = false;
            this.dgvHistorico.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistorico.BackgroundColor = System.Drawing.Color.White; this.dgvHistorico.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHistorico.ReadOnly = true; this.dgvHistorico.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistorico.MultiSelect = false; this.dgvHistorico.RowHeadersVisible = false;
            this.dgvHistorico.GridColor = System.Drawing.Color.FromArgb(220, 220, 230);
            this.dgvHistorico.Location = new System.Drawing.Point(15, 78); this.dgvHistorico.Size = new System.Drawing.Size(1070, 450);
            headerStyle.BackColor = System.Drawing.Color.FromArgb(20, 50, 30); headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvHistorico.ColumnHeadersDefaultCellStyle = headerStyle; this.dgvHistorico.ColumnHeadersHeight = 36;
            this.dgvHistorico.RowTemplate.Height = 28; this.dgvHistorico.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvHistorico.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 246, 255);

            this.colCodigo.Name  = "colCodigo";  this.colCodigo.HeaderText  = "Código";      this.colCodigo.FillWeight  = 120F;
            this.colPlaca.Name   = "colPlaca";   this.colPlaca.HeaderText   = "Placa";        this.colPlaca.FillWeight   = 70F;
            this.colModelo.Name  = "colModelo";  this.colModelo.HeaderText  = "Modelo";       this.colModelo.FillWeight  = 140F;
            this.colTipo.Name    = "colTipo";    this.colTipo.HeaderText    = "Tipo";         this.colTipo.FillWeight    = 70F;
            this.colVaga.Name    = "colVaga";    this.colVaga.HeaderText    = "Vaga";         this.colVaga.FillWeight    = 55F;
            this.colEntrada.Name = "colEntrada"; this.colEntrada.HeaderText = "Entrada";      this.colEntrada.FillWeight = 110F;
            this.colSaida.Name   = "colSaida";   this.colSaida.HeaderText   = "Saída";        this.colSaida.FillWeight   = 110F;
            this.colPerm.Name    = "colPerm";    this.colPerm.HeaderText    = "Perm.";        this.colPerm.FillWeight    = 75F;
            this.colValor.Name   = "colValor";   this.colValor.HeaderText   = "Valor (R$)";  this.colValor.FillWeight   = 80F;
            this.colStatus.Name  = "colStatus";  this.colStatus.HeaderText  = "Status";       this.colStatus.FillWeight  = 70F;
            this.dgvHistorico.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colCodigo, this.colPlaca, this.colModelo, this.colTipo, this.colVaga,
                this.colEntrada, this.colSaida, this.colPerm, this.colValor, this.colStatus });

            this.pnlBotoes.BackColor = System.Drawing.Color.FromArgb(245, 246, 250); this.pnlBotoes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBotoes.Dock = System.Windows.Forms.DockStyle.Bottom; this.pnlBotoes.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlBotoes.Size = new System.Drawing.Size(1100, 55); this.pnlBotoes.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnAtualizar, this.btnFechar, this.lblResumo });

            this.btnAtualizar.BackColor = System.Drawing.Color.FromArgb(20, 50, 30); this.btnAtualizar.FlatAppearance.BorderSize = 0; this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold); this.btnAtualizar.ForeColor = System.Drawing.Color.White; this.btnAtualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAtualizar.Location = new System.Drawing.Point(13, 10); this.btnAtualizar.Size = new System.Drawing.Size(130, 34); this.btnAtualizar.Text = "↻  Atualizar";
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);

            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(108, 117, 125); this.btnFechar.FlatAppearance.BorderSize = 0; this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.btnFechar.ForeColor = System.Drawing.Color.White; this.btnFechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFechar.Location = new System.Drawing.Point(155, 10); this.btnFechar.Size = new System.Drawing.Size(110, 34); this.btnFechar.Text = "✕  Fechar";
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            this.lblResumo.AutoSize = true; this.lblResumo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResumo.ForeColor = System.Drawing.Color.FromArgb(20, 50, 30); this.lblResumo.Location = new System.Drawing.Point(290, 20);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White; this.ClientSize = new System.Drawing.Size(1100, 590);
            this.Controls.Add(this.dgvHistorico); this.Controls.Add(this.pnlBotoes); this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F); this.Name = "FormHistorico";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; this.Text = "Histórico Completo";

            this.pnlHeader.ResumeLayout(false); this.pnlHeader.PerformLayout();
            this.pnlBotoes.ResumeLayout(false); this.pnlBotoes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorico)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo, lblSubtitulo;
        private System.Windows.Forms.DataGridView dgvHistorico;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo, colPlaca, colModelo, colTipo, colVaga, colEntrada, colSaida, colPerm, colValor, colStatus;
        private System.Windows.Forms.Panel pnlBotoes;
        private System.Windows.Forms.Button btnAtualizar, btnFechar;
        private System.Windows.Forms.Label lblResumo;
    }
}
