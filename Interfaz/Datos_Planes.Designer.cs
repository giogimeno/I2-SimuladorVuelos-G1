namespace Interfaz
{
    partial class Datos_Planes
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
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.TBID = new System.Windows.Forms.TextBox();
            this.X0TB = new System.Windows.Forms.TextBox();
            this.VELTB = new System.Windows.Forms.TextBox();
            this.Y0TB = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.YFTB = new System.Windows.Forms.TextBox();
            this.XFTB = new System.Windows.Forms.TextBox();
            this.ACEPTARBTN = new System.Windows.Forms.Button();
            this.AUTORRELLENARBTN = new System.Windows.Forms.Button();
            this.CARGARARCHIVOBTN = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.airlineTB = new System.Windows.Forms.TextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(45, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(261, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "CREAR PLAN DE VUELO";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 105);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(113, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Identificador";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 166);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Coordenadas";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 263);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Velocidad";
            // 
            // TBID
            // 
            this.TBID.Location = new System.Drawing.Point(169, 105);
            this.TBID.Name = "TBID";
            this.TBID.Size = new System.Drawing.Size(94, 22);
            this.TBID.TabIndex = 5;
            // 
            // X0TB
            // 
            this.X0TB.Location = new System.Drawing.Point(175, 150);
            this.X0TB.Name = "X0TB";
            this.X0TB.Size = new System.Drawing.Size(39, 22);
            this.X0TB.TabIndex = 7;
            // 
            // VELTB
            // 
            this.VELTB.Location = new System.Drawing.Point(169, 263);
            this.VELTB.Name = "VELTB";
            this.VELTB.Size = new System.Drawing.Size(94, 22);
            this.VELTB.TabIndex = 9;
            // 
            // Y0TB
            // 
            this.Y0TB.Location = new System.Drawing.Point(220, 150);
            this.Y0TB.Name = "Y0TB";
            this.Y0TB.Size = new System.Drawing.Size(39, 22);
            this.Y0TB.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(198, 130);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 16);
            this.label6.TabIndex = 13;
            this.label6.Text = "Inicio";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(198, 182);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(36, 16);
            this.label7.TabIndex = 16;
            this.label7.Text = "Final";
            // 
            // YFTB
            // 
            this.YFTB.Location = new System.Drawing.Point(220, 201);
            this.YFTB.Name = "YFTB";
            this.YFTB.Size = new System.Drawing.Size(39, 22);
            this.YFTB.TabIndex = 15;
            // 
            // XFTB
            // 
            this.XFTB.Location = new System.Drawing.Point(175, 201);
            this.XFTB.Name = "XFTB";
            this.XFTB.Size = new System.Drawing.Size(39, 22);
            this.XFTB.TabIndex = 14;
            // 
            // ACEPTARBTN
            // 
            this.ACEPTARBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ACEPTARBTN.Location = new System.Drawing.Point(129, 310);
            this.ACEPTARBTN.Name = "ACEPTARBTN";
            this.ACEPTARBTN.Size = new System.Drawing.Size(168, 53);
            this.ACEPTARBTN.TabIndex = 23;
            this.ACEPTARBTN.Text = "Aceptar";
            this.ACEPTARBTN.UseVisualStyleBackColor = true;
            this.ACEPTARBTN.Click += new System.EventHandler(this.button1_Click);
            // 
            // AUTORRELLENARBTN
            // 
            this.AUTORRELLENARBTN.Location = new System.Drawing.Point(129, 369);
            this.AUTORRELLENARBTN.Name = "AUTORRELLENARBTN";
            this.AUTORRELLENARBTN.Size = new System.Drawing.Size(168, 29);
            this.AUTORRELLENARBTN.TabIndex = 24;
            this.AUTORRELLENARBTN.Text = "Autorellenar";
            this.AUTORRELLENARBTN.UseVisualStyleBackColor = true;
            this.AUTORRELLENARBTN.Click += new System.EventHandler(this.autoRelleno_Click);
            // 
            // CARGARARCHIVOBTN
            // 
            this.CARGARARCHIVOBTN.Location = new System.Drawing.Point(129, 404);
            this.CARGARARCHIVOBTN.Name = "CARGARARCHIVOBTN";
            this.CARGARARCHIVOBTN.Size = new System.Drawing.Size(168, 30);
            this.CARGARARCHIVOBTN.TabIndex = 0;
            this.CARGARARCHIVOBTN.Text = "Cargar Archivo";
            this.CARGARARCHIVOBTN.UseVisualStyleBackColor = true;
            this.CARGARARCHIVOBTN.Click += new System.EventHandler(this.button2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 20);
            this.label2.TabIndex = 25;
            this.label2.Text = "Operador";
            // 
            // airlineTB
            // 
            this.airlineTB.Location = new System.Drawing.Point(169, 77);
            this.airlineTB.Name = "airlineTB";
            this.airlineTB.Size = new System.Drawing.Size(94, 22);
            this.airlineTB.TabIndex = 26;
            // 
            // Datos_Planes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(347, 450);
            this.Controls.Add(this.airlineTB);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.CARGARARCHIVOBTN);
            this.Controls.Add(this.AUTORRELLENARBTN);
            this.Controls.Add(this.ACEPTARBTN);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.YFTB);
            this.Controls.Add(this.XFTB);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Y0TB);
            this.Controls.Add(this.VELTB);
            this.Controls.Add(this.X0TB);
            this.Controls.Add(this.TBID);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Name = "Datos_Planes";
            this.Text = "Datos_Planes";
            this.Load += new System.EventHandler(this.Datos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox TBID;
        private System.Windows.Forms.TextBox X0TB;
        private System.Windows.Forms.TextBox VELTB;
        private System.Windows.Forms.TextBox Y0TB;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox YFTB;
        private System.Windows.Forms.TextBox XFTB;
        private System.Windows.Forms.Button ACEPTARBTN;
        private System.Windows.Forms.Button AUTORRELLENARBTN;
        private System.Windows.Forms.Button CARGARARCHIVOBTN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox airlineTB;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}