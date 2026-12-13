namespace Interfaz
{
    partial class Form_Principal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.opcionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.añadirDatosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.añadirTiempoYDistanciaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.iniciarSimulaciónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionarCompañíasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.meteorologíaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultarMETARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.opcionesToolStripMenuItem,
            this.meteorologíaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(6, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1132, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // opcionesToolStripMenuItem
            // 
            this.opcionesToolStripMenuItem.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.opcionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.añadirDatosToolStripMenuItem,
            this.añadirTiempoYDistanciaToolStripMenuItem,
            this.iniciarSimulaciónToolStripMenuItem,
            this.gestionarCompañíasToolStripMenuItem});
            this.opcionesToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.opcionesToolStripMenuItem.Name = "opcionesToolStripMenuItem";
            this.opcionesToolStripMenuItem.Size = new System.Drawing.Size(87, 24);
            this.opcionesToolStripMenuItem.Text = "Opciones";
            // 
            // añadirDatosToolStripMenuItem
            // 
            this.añadirDatosToolStripMenuItem.Name = "añadirDatosToolStripMenuItem";
            this.añadirDatosToolStripMenuItem.Size = new System.Drawing.Size(305, 26);
            this.añadirDatosToolStripMenuItem.Text = "Añadir Datos_Planes de Planes";
            this.añadirDatosToolStripMenuItem.Click += new System.EventHandler(this.añadirDatosToolStripMenuItem_Click);
            // 
            // añadirTiempoYDistanciaToolStripMenuItem
            // 
            this.añadirTiempoYDistanciaToolStripMenuItem.Name = "añadirTiempoYDistanciaToolStripMenuItem";
            this.añadirTiempoYDistanciaToolStripMenuItem.Size = new System.Drawing.Size(305, 26);
            this.añadirTiempoYDistanciaToolStripMenuItem.Text = "Añadir Tiempo y Distancia";
            this.añadirTiempoYDistanciaToolStripMenuItem.Click += new System.EventHandler(this.añadirTiempoYDistanciaToolStripMenuItem_Click);
            // 
            // iniciarSimulaciónToolStripMenuItem
            // 
            this.iniciarSimulaciónToolStripMenuItem.Name = "iniciarSimulaciónToolStripMenuItem";
            this.iniciarSimulaciónToolStripMenuItem.Size = new System.Drawing.Size(305, 26);
            this.iniciarSimulaciónToolStripMenuItem.Text = "Iniciar Simulación";
            this.iniciarSimulaciónToolStripMenuItem.Click += new System.EventHandler(this.iniciarSimulaciónToolStripMenuItem_Click);
            // 
            // gestionarCompañíasToolStripMenuItem
            // 
            this.gestionarCompañíasToolStripMenuItem.Name = "gestionarCompañíasToolStripMenuItem";
            this.gestionarCompañíasToolStripMenuItem.Size = new System.Drawing.Size(305, 26);
            this.gestionarCompañíasToolStripMenuItem.Text = "Gestionar Compañías";
            this.gestionarCompañíasToolStripMenuItem.Click += new System.EventHandler(this.gestionarCompañíasToolStripMenuItem_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // meteorologíaToolStripMenuItem
            // 
            this.meteorologíaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.consultarMETARToolStripMenuItem});
            this.meteorologíaToolStripMenuItem.Name = "meteorologíaToolStripMenuItem";
            this.meteorologíaToolStripMenuItem.Size = new System.Drawing.Size(114, 24);
            this.meteorologíaToolStripMenuItem.Text = "Meteorología";
            // 
            // consultarMETARToolStripMenuItem
            // 
            this.consultarMETARToolStripMenuItem.Name = "consultarMETARToolStripMenuItem";
            this.consultarMETARToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.consultarMETARToolStripMenuItem.Text = "Consultar METAR";
            this.consultarMETARToolStripMenuItem.Click += new System.EventHandler(this.consultarMETARToolStripMenuItem_Click);
            // 
            // Form_Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1132, 703);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form_Principal";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem opcionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem añadirDatosToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem añadirTiempoYDistanciaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem iniciarSimulaciónToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionarCompañíasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem meteorologíaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarMETARToolStripMenuItem;
    }
}

