namespace Interfaz
{
    partial class MostrarDistancia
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
            this.tituloLabel = new System.Windows.Forms.Label();
            this.distanciaGrid = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.distanciaGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // tituloLabel
            // 
            this.tituloLabel.AutoSize = true;
            this.tituloLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tituloLabel.Location = new System.Drawing.Point(12, 19);
            this.tituloLabel.Name = "tituloLabel";
            this.tituloLabel.Size = new System.Drawing.Size(266, 18);
            this.tituloLabel.TabIndex = 0;
            this.tituloLabel.Text = "Distancia entre aeronaves vecinas";
            this.tituloLabel.Click += new System.EventHandler(this.tituloLabel_Click);
            // 
            // distanciaGrid
            // 
            this.distanciaGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.distanciaGrid.Location = new System.Drawing.Point(12, 67);
            this.distanciaGrid.Name = "distanciaGrid";
            this.distanciaGrid.RowHeadersWidth = 51;
            this.distanciaGrid.RowTemplate.Height = 24;
            this.distanciaGrid.Size = new System.Drawing.Size(266, 193);
            this.distanciaGrid.TabIndex = 1;
            // 
            // MostrarDistancia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(507, 337);
            this.Controls.Add(this.distanciaGrid);
            this.Controls.Add(this.tituloLabel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MostrarDistancia";
            this.Text = "MostrarDistancia";
            this.Load += new System.EventHandler(this.MostrarDistancia_Load);
            ((System.ComponentModel.ISupportInitialize)(this.distanciaGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label tituloLabel;
        private System.Windows.Forms.DataGridView distanciaGrid;
    }
}