namespace Estacionamento.Forms
{
    partial class FormListaVeiculos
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
            this.pnlHeader      = new System.Windows.Forms.Panel();
            this.lblTitulo      = new System.Windows.Forms.Label();
            this.lblSubtitulo   = new System.Windows.Forms.Label();
            this.pnlBotoes      = new System.Windows.Forms.Panel();
            this.btnAtualizar   = new System.Windows.Forms.Button();
            this.btnExcluir     = new System.Windows.Forms.Button();
            this.btnFechar      = new System.Windows.Forms.Button();
            this.lblTotal       = new System.Windows.Forms.Label();
            this.dgvVeiculos    = new System.Windows.Forms.DataGridView();
            this.colId          = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlaca       = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModelo      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCor         = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo        = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCadastrado  = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlHeader.SuspendLayout();
            this.pnlBotoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVeiculos)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(860, 65);

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(15, 8);
            this.lblTitulo.Text = "📋  Lista de Veículos Cadastrados";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(180, 180, 220);
            this.lblSubtitulo.Location = new System.Drawing.Point(17, 38);
            this.lblSubtitulo.Text = "Todos os veículos registrados no sistema";

            this.dgvVeiculos.AllowUserToAddRows    = false;
            this.dgvVeiculos.AllowUserToDeleteRows = false;
            this.dgvVeiculos.AutoSizeColumnsMode   = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVeiculos.BackgroundColor        = System.Drawing.Color.White;
            this.dgvVeiculos.BorderStyle            = System.Windows.Forms.BorderStyle.None;
            this.dgvVeiculos.ReadOnly               = true;
            this.dgvVeiculos.SelectionMode          = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVeiculos.MultiSelect            = false;
            this.dgvVeiculos.RowHeadersVisible      = false;
            this.dgvVeiculos.GridColor              = System.Drawing.Color.FromArgb(220, 220, 230);
            this.dgvVeiculos.Location = new System.Drawing.Point(15, 78);
            this.dgvVeiculos.Size     = new System.Drawing.Size(830, 430);

            headerStyle.BackColor  = System.Drawing.Color.FromArgb(20, 50, 30);
            headerStyle.ForeColor  = System.Drawing.Color.White;
            headerStyle.Font       = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvVeiculos.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvVeiculos.ColumnHeadersHeight           = 36;
            this.dgvVeiculos.RowTemplate.Height            = 30;
            this.dgvVeiculos.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.dgvVeiculos.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 246, 255);

            this.colId.Name        = "colId";       this.colId.HeaderText        = "ID";          this.colId.FillWeight        = 30F;
            this.colPlaca.Name     = "colPlaca";    this.colPlaca.HeaderText     = "Placa";        this.colPlaca.FillWeight     = 80F;
            this.colModelo.Name    = "colModelo";   this.colModelo.HeaderText    = "Modelo";       this.colModelo.FillWeight    = 180F;
            this.colCor.Name       = "colCor";      this.colCor.HeaderText       = "Cor";          this.colCor.FillWeight       = 100F;
            this.colTipo.Name      = "colTipo";     this.colTipo.HeaderText      = "Tipo";         this.colTipo.FillWeight      = 80F;
            this.colCadastrado.Name= "colCad";      this.colCadastrado.HeaderText= "Cadastrado em";this.colCadastrado.FillWeight= 120F;
            this.dgvVeiculos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId, this.colPlaca, this.colModelo, this.colCor, this.colTipo, this.colCadastrado });

            this.pnlBotoes.BackColor    = System.Drawing.Color.FromArgb(245, 246, 250);
            this.pnlBotoes.BorderStyle  = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBotoes.Dock         = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotoes.Padding      = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlBotoes.Size         = new System.Drawing.Size(860, 55);
            this.pnlBotoes.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnAtualizar, this.btnExcluir, this.btnFechar, this.lblTotal });

            this.btnAtualizar.BackColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.btnAtualizar.FlatAppearance.BorderSize = 0; this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAtualizar.ForeColor = System.Drawing.Color.White; this.btnAtualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAtualizar.Location = new System.Drawing.Point(13, 10); this.btnAtualizar.Size = new System.Drawing.Size(130, 34);
            this.btnAtualizar.Text = "↻  Atualizar"; this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);

            this.btnExcluir.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnExcluir.FlatAppearance.BorderSize = 0; this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluir.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnExcluir.ForeColor = System.Drawing.Color.White; this.btnExcluir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExcluir.Location = new System.Drawing.Point(155, 10); this.btnExcluir.Size = new System.Drawing.Size(120, 34);
            this.btnExcluir.Text = "🗑  Excluir"; this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);

            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnFechar.FlatAppearance.BorderSize = 0; this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnFechar.ForeColor = System.Drawing.Color.White; this.btnFechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFechar.Location = new System.Drawing.Point(287, 10); this.btnFechar.Size = new System.Drawing.Size(110, 34);
            this.btnFechar.Text = "✕  Fechar"; this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            this.lblTotal.AutoSize = true; this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(20, 50, 30);
            this.lblTotal.Location = new System.Drawing.Point(420, 20);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(860, 580);
            this.Controls.Add(this.dgvVeiculos);
            this.Controls.Add(this.pnlBotoes);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormListaVeiculos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Lista de Veículos";

            this.pnlHeader.ResumeLayout(false); this.pnlHeader.PerformLayout();
            this.pnlBotoes.ResumeLayout(false); this.pnlBotoes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVeiculos)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.DataGridView dgvVeiculos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlaca;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModelo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCadastrado;
        private System.Windows.Forms.Panel pnlBotoes;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnFechar;
        private System.Windows.Forms.Label lblTotal;
    }
}
