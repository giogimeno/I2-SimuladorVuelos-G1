using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;

namespace Interfaz
{
    public partial class InformacionAvion : Form
    {
        FlightPlan planvuelo;  //creamos un flightplan que recibirá el constructor
        public InformacionAvion(FlightPlan planvuelo) //recibimos un flightplan
        {
            InitializeComponent();

            this.planvuelo = planvuelo;

            this.Text = "Información de la aeronave";

            //Ahora rellenamos la tabla con la info del flightplan que ha recibido nuestra función

            tablainfo.Rows.Add("Identificador", planvuelo.GetId());
            tablainfo.Rows.Add("Operador", planvuelo.GetOperador());
            Gestion mi_base = new Gestion();
            mi_base.Iniciar();
            Compañia compania = mi_base.DameCompania(planvuelo.GetOperador());
            mi_base.Cerrar();

            if (compania != null)
            {
                tablainfo.Rows.Add("Teléfono compañía", compania.GetTelefono());
                tablainfo.Rows.Add("Email compañía", compania.GetEmail());
            }
            else
            {
                tablainfo.Rows.Add("Teléfono compañía", "No disponible");
                tablainfo.Rows.Add("Email compañía", "No disponible");
            }
            tablainfo.Rows.Add("Velocidad", Convert.ToInt32(planvuelo.GetVelocidad()));
            tablainfo.Rows.Add("Posición actual X", Convert.ToInt16(planvuelo.GetActualPosition().GetX()));
            tablainfo.Rows.Add("Posición actual Y", Convert.ToInt16(planvuelo.GetActualPosition().GetY()));
            tablainfo.Rows.Add("Posición final X", Convert.ToInt16(planvuelo.GetFinalPosition().GetX()));
            tablainfo.Rows.Add("Posición final Y", Convert.ToInt16(planvuelo.GetFinalPosition().GetY()));
            
            foreach (DataGridViewColumn columna in tablainfo.Columns)
            { columna.SortMode = DataGridViewColumnSortMode.NotSortable; }
            tablainfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            tablainfo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            tablainfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tablainfo.RowHeadersVisible = false;
            tablainfo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablainfo.MultiSelect = false;
            tablainfo.ReadOnly = true;
            tablainfo.AllowUserToAddRows = false;
            tablainfo.AllowUserToDeleteRows = false;
            tablainfo.AllowUserToResizeColumns = false;
            tablainfo.AllowUserToResizeRows = false;
            tablainfo.BorderStyle = BorderStyle.None;
            tablainfo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablainfo.RowHeadersVisible = false;
            tablainfo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tablainfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            tablainfo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            tablainfo.ScrollBars = ScrollBars.None;
            tablainfo.AutoSize = true;

            tablainfo.Dock = DockStyle.None;
            tablainfo.AutoSize = true;
            tablainfo.AutoResizeColumns();
            tablainfo.AutoResizeRows();

            this.ClientSize = new Size(
                tablainfo.Width + 40,
                tablainfo.Height + 60
            );

            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.StartPosition = FormStartPosition.CenterScreen;
            TemaOscuro oscuro = new TemaOscuro();
            oscuro.AplicarTemaOscuro(this);

            tablainfo.BackgroundColor = Color.FromArgb(30, 30, 30);
            tablainfo.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            tablainfo.DefaultCellStyle.ForeColor = Color.White;
            tablainfo.EnableHeadersVisualStyles = false;
            tablainfo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(28, 28, 28);
            tablainfo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            
        }

        private void InformacionAvion_Load(object sender, EventArgs e)
        {

        }
    }
}
