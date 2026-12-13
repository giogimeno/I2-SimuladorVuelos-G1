namespace Interfaz
{
    partial class InformaciónDosVuelos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.vuelostabla = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Operador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.labelinfo1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.vuelostabla)).BeginInit();
            this.SuspendLayout();
            // 
            // vuelostabla
            // 
            this.vuelostabla.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.vuelostabla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Operador,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6});
            this.vuelostabla.Location = new System.Drawing.Point(42, 58);
            this.vuelostabla.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.vuelostabla.Name = "vuelostabla";
            this.vuelostabla.RowHeadersWidth = 62;
            this.vuelostabla.RowTemplate.Height = 28;
            this.vuelostabla.Size = new System.Drawing.Size(890, 263);
            this.vuelostabla.TabIndex = 0;
            this.vuelostabla.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.vuelostabla_CellClick);
            this.vuelostabla.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.vuelostabla_CellClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Identificador";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.Width = 150;
            // 
            // Operador
            // 
            this.Operador.HeaderText = "Operador";
            this.Operador.MinimumWidth = 6;
            this.Operador.Name = "Operador";
            this.Operador.Width = 125;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Posición actual X";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.Width = 125;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Posición actual Y";
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            this.Column3.Width = 125;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Posición final X";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            this.Column4.Width = 125;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Posición final Y";
            this.Column5.MinimumWidth = 8;
            this.Column5.Name = "Column5";
            this.Column5.Width = 125;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Velocidad";
            this.Column6.MinimumWidth = 8;
            this.Column6.Name = "Column6";
            this.Column6.Width = 150;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(39, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(230, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "Información de las aeronaves";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // labelinfo1
            // 
            this.labelinfo1.AutoSize = true;
            this.labelinfo1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.labelinfo1.Location = new System.Drawing.Point(514, 22);
            this.labelinfo1.Name = "labelinfo1";
            this.labelinfo1.Size = new System.Drawing.Size(417, 18);
            this.labelinfo1.TabIndex = 2;
            this.labelinfo1.Text = "Clique sobre un vuelo para counsultar la distancia a las demás";
            this.labelinfo1.Click += new System.EventHandler(this.label2_Click);
            // 
            // InformaciónDosVuelos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1033, 477);
            this.Controls.Add(this.labelinfo1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.vuelostabla);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "InformaciónDosVuelos";
            this.Text = "InformaciónDosVuelos";
            this.Load += new System.EventHandler(this.InformaciónDosVuelos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vuelostabla)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView vuelostabla;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Operador;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.Label labelinfo1;
    }
}