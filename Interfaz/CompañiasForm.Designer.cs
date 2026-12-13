namespace Interfaz
{
    partial class CompañiasForm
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
            this.components = new System.ComponentModel.Container();
            this.tabla = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nombreBox = new System.Windows.Forms.TextBox();
            this.telefonoBox = new System.Windows.Forms.TextBox();
            this.emailBox = new System.Windows.Forms.TextBox();
            this.borrarBtn = new System.Windows.Forms.Button();
            this.cerrarBtn = new System.Windows.Forms.Button();
            this.añadirBtn = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.tabla)).BeginInit();
            this.SuspendLayout();
            // 
            // tabla
            // 
            this.tabla.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tabla.Location = new System.Drawing.Point(31, 93);
            this.tabla.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabla.Name = "tabla";
            this.tabla.RowHeadersWidth = 62;
            this.tabla.RowTemplate.Height = 28;
            this.tabla.Size = new System.Drawing.Size(446, 238);
            this.tabla.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(532, 106);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 18);
            this.label3.TabIndex = 4;
            this.label3.Text = "Nombre: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(543, 198);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 18);
            this.label4.TabIndex = 5;
            this.label4.Text = "Email: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(526, 154);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 18);
            this.label5.TabIndex = 6;
            this.label5.Text = "Teléfono: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label1.Location = new System.Drawing.Point(309, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(209, 24);
            this.label1.TabIndex = 7;
            this.label1.Text = "COMPAÑÍAS AÉREAS ";
            // 
            // nombreBox
            // 
            this.nombreBox.Location = new System.Drawing.Point(605, 103);
            this.nombreBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nombreBox.Name = "nombreBox";
            this.nombreBox.Size = new System.Drawing.Size(162, 22);
            this.nombreBox.TabIndex = 8;
            // 
            // telefonoBox
            // 
            this.telefonoBox.Location = new System.Drawing.Point(610, 154);
            this.telefonoBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.telefonoBox.Name = "telefonoBox";
            this.telefonoBox.Size = new System.Drawing.Size(162, 22);
            this.telefonoBox.TabIndex = 9;
            // 
            // emailBox
            // 
            this.emailBox.Location = new System.Drawing.Point(605, 195);
            this.emailBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.emailBox.Name = "emailBox";
            this.emailBox.Size = new System.Drawing.Size(162, 22);
            this.emailBox.TabIndex = 10;
            // 
            // borrarBtn
            // 
            this.borrarBtn.Location = new System.Drawing.Point(31, 381);
            this.borrarBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.borrarBtn.Name = "borrarBtn";
            this.borrarBtn.Size = new System.Drawing.Size(305, 37);
            this.borrarBtn.TabIndex = 11;
            this.borrarBtn.Text = "Borrar Compañía Seleccionada en Tabla";
            this.borrarBtn.UseVisualStyleBackColor = true;
            this.borrarBtn.Click += new System.EventHandler(this.borrarBtn_Click);
            // 
            // cerrarBtn
            // 
            this.cerrarBtn.Location = new System.Drawing.Point(404, 381);
            this.cerrarBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cerrarBtn.Name = "cerrarBtn";
            this.cerrarBtn.Size = new System.Drawing.Size(154, 37);
            this.cerrarBtn.TabIndex = 12;
            this.cerrarBtn.Text = "Cerrar";
            this.cerrarBtn.UseVisualStyleBackColor = true;
            this.cerrarBtn.Click += new System.EventHandler(this.cerrarBtn_Click);
            // 
            // añadirBtn
            // 
            this.añadirBtn.Location = new System.Drawing.Point(578, 246);
            this.añadirBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.añadirBtn.Name = "añadirBtn";
            this.añadirBtn.Size = new System.Drawing.Size(133, 37);
            this.añadirBtn.TabIndex = 13;
            this.añadirBtn.Text = "Añadir";
            this.añadirBtn.UseVisualStyleBackColor = true;
            this.añadirBtn.Click += new System.EventHandler(this.añadirBtn_Click);
            // 
            // CompañiasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(837, 436);
            this.Controls.Add(this.añadirBtn);
            this.Controls.Add(this.cerrarBtn);
            this.Controls.Add(this.borrarBtn);
            this.Controls.Add(this.emailBox);
            this.Controls.Add(this.telefonoBox);
            this.Controls.Add(this.nombreBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tabla);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "CompañiasForm";
            this.Text = "CompañiasForm";
            this.Load += new System.EventHandler(this.CompañiasForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tabla)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView tabla;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox nombreBox;
        private System.Windows.Forms.TextBox telefonoBox;
        private System.Windows.Forms.TextBox emailBox;
        private System.Windows.Forms.Button borrarBtn;
        private System.Windows.Forms.Button cerrarBtn;
        private System.Windows.Forms.Button añadirBtn;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}