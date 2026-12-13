namespace FlightLib
{
    partial class Información_Meteorológica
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
            this.LabelInfo = new System.Windows.Forms.Label();
            this.TBICAO = new System.Windows.Forms.TextBox();
            this.LabelTitulo = new System.Windows.Forms.Label();
            this.LabelHora = new System.Windows.Forms.Label();
            this.AyudaF1 = new System.Windows.Forms.HelpProvider();
            this.TimerHora = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.TBObs = new System.Windows.Forms.TextBox();
            this.TBRAWMETAR = new System.Windows.Forms.TextBox();
            this.TBQNH = new System.Windows.Forms.TextBox();
            this.TBTEMP_PROC = new System.Windows.Forms.TextBox();
            this.TBCLOUD = new System.Windows.Forms.TextBox();
            this.TBPHEN = new System.Windows.Forms.TextBox();
            this.TBRVR = new System.Windows.Forms.TextBox();
            this.TBWIND = new System.Windows.Forms.TextBox();
            this.ConsultaBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LabelInfo
            // 
            this.LabelInfo.AutoSize = true;
            this.LabelInfo.Location = new System.Drawing.Point(32, 67);
            this.LabelInfo.Name = "LabelInfo";
            this.LabelInfo.Size = new System.Drawing.Size(85, 16);
            this.LabelInfo.TabIndex = 0;
            this.LabelInfo.Text = "Código ICAO";
            // 
            // TBICAO
            // 
            this.TBICAO.Location = new System.Drawing.Point(123, 64);
            this.TBICAO.Name = "TBICAO";
            this.TBICAO.Size = new System.Drawing.Size(100, 22);
            this.TBICAO.TabIndex = 1;
            // 
            // LabelTitulo
            // 
            this.LabelTitulo.AutoSize = true;
            this.LabelTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.8F);
            this.LabelTitulo.Location = new System.Drawing.Point(29, 20);
            this.LabelTitulo.Name = "LabelTitulo";
            this.LabelTitulo.Size = new System.Drawing.Size(488, 31);
            this.LabelTitulo.TabIndex = 2;
            this.LabelTitulo.Text = "Consulta de estaciones meteorológicas";
            this.LabelTitulo.Click += new System.EventHandler(this.label1_Click);
            // 
            // LabelHora
            // 
            this.LabelHora.AutoSize = true;
            this.LabelHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F);
            this.LabelHora.Location = new System.Drawing.Point(573, 27);
            this.LabelHora.Name = "LabelHora";
            this.LabelHora.Size = new System.Drawing.Size(215, 22);
            this.LabelHora.TabIndex = 4;
            this.LabelHora.Text = "DD/MM/AAAA HH:MM:SS";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 141);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "RAW METAR";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(32, 193);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Viento";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 218);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Visibilidad (RVR)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(32, 243);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(133, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Fenómenos actuales";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(32, 271);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 16);
            this.label5.TabIndex = 9;
            this.label5.Text = "Nubes";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(32, 298);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(146, 16);
            this.label6.TabIndex = 10;
            this.label6.Text = "Temperatura y P.Rocío";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(32, 325);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(131, 16);
            this.label7.TabIndex = 11;
            this.label7.Text = "QNH (P.Atmosférica)";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(34, 355);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(173, 16);
            this.label8.TabIndex = 12;
            this.label8.Text = "Observaciones Adicionales";
            // 
            // TBObs
            // 
            this.TBObs.Location = new System.Drawing.Point(213, 352);
            this.TBObs.Name = "TBObs";
            this.TBObs.Size = new System.Drawing.Size(311, 22);
            this.TBObs.TabIndex = 13;
            // 
            // TBRAWMETAR
            // 
            this.TBRAWMETAR.Location = new System.Drawing.Point(128, 138);
            this.TBRAWMETAR.Name = "TBRAWMETAR";
            this.TBRAWMETAR.Size = new System.Drawing.Size(618, 22);
            this.TBRAWMETAR.TabIndex = 14;
            // 
            // TBQNH
            // 
            this.TBQNH.Location = new System.Drawing.Point(213, 322);
            this.TBQNH.Name = "TBQNH";
            this.TBQNH.Size = new System.Drawing.Size(311, 22);
            this.TBQNH.TabIndex = 15;
            // 
            // TBTEMP_PROC
            // 
            this.TBTEMP_PROC.Location = new System.Drawing.Point(213, 295);
            this.TBTEMP_PROC.Name = "TBTEMP_PROC";
            this.TBTEMP_PROC.Size = new System.Drawing.Size(311, 22);
            this.TBTEMP_PROC.TabIndex = 16;
            // 
            // TBCLOUD
            // 
            this.TBCLOUD.Location = new System.Drawing.Point(213, 265);
            this.TBCLOUD.Name = "TBCLOUD";
            this.TBCLOUD.Size = new System.Drawing.Size(311, 22);
            this.TBCLOUD.TabIndex = 17;
            // 
            // TBPHEN
            // 
            this.TBPHEN.Location = new System.Drawing.Point(213, 240);
            this.TBPHEN.Name = "TBPHEN";
            this.TBPHEN.Size = new System.Drawing.Size(311, 22);
            this.TBPHEN.TabIndex = 18;
            // 
            // TBRVR
            // 
            this.TBRVR.Location = new System.Drawing.Point(213, 215);
            this.TBRVR.Name = "TBRVR";
            this.TBRVR.Size = new System.Drawing.Size(311, 22);
            this.TBRVR.TabIndex = 19;
            // 
            // TBWIND
            // 
            this.TBWIND.Location = new System.Drawing.Point(213, 190);
            this.TBWIND.Name = "TBWIND";
            this.TBWIND.Size = new System.Drawing.Size(311, 22);
            this.TBWIND.TabIndex = 20;
            // 
            // ConsultaBTN
            // 
            this.ConsultaBTN.BackColor = System.Drawing.SystemColors.Control;
            this.ConsultaBTN.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ConsultaBTN.Location = new System.Drawing.Point(244, 64);
            this.ConsultaBTN.Name = "ConsultaBTN";
            this.ConsultaBTN.Size = new System.Drawing.Size(119, 23);
            this.ConsultaBTN.TabIndex = 21;
            this.ConsultaBTN.Text = "Consultar";
            this.ConsultaBTN.UseVisualStyleBackColor = false;
            this.ConsultaBTN.Click += new System.EventHandler(this.ConsultaBTN_Click);
            // 
            // Información_Meteorológica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ConsultaBTN);
            this.Controls.Add(this.TBWIND);
            this.Controls.Add(this.TBRVR);
            this.Controls.Add(this.TBPHEN);
            this.Controls.Add(this.TBCLOUD);
            this.Controls.Add(this.TBTEMP_PROC);
            this.Controls.Add(this.TBQNH);
            this.Controls.Add(this.TBRAWMETAR);
            this.Controls.Add(this.TBObs);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LabelHora);
            this.Controls.Add(this.LabelTitulo);
            this.Controls.Add(this.TBICAO);
            this.Controls.Add(this.LabelInfo);
            this.Name = "Información_Meteorológica";
            this.Text = "Información_Meteorológica";
            this.Load += new System.EventHandler(this.Información_Meteorológica_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LabelInfo;
        private System.Windows.Forms.TextBox TBICAO;
        private System.Windows.Forms.Label LabelTitulo;
        private System.Windows.Forms.Label LabelHora;
        private System.Windows.Forms.HelpProvider AyudaF1;
        private System.Windows.Forms.Timer TimerHora;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox TBObs;
        private System.Windows.Forms.TextBox TBRAWMETAR;
        private System.Windows.Forms.TextBox TBQNH;
        private System.Windows.Forms.TextBox TBTEMP_PROC;
        private System.Windows.Forms.TextBox TBCLOUD;
        private System.Windows.Forms.TextBox TBPHEN;
        private System.Windows.Forms.TextBox TBRVR;
        private System.Windows.Forms.TextBox TBWIND;
        private System.Windows.Forms.Button ConsultaBTN;
    }
}