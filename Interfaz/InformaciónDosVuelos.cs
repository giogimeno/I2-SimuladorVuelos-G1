using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interfaz
{
    public partial class InformaciónDosVuelos : Form
    {
        FlightPlanList listaPlanes;
        
        public InformaciónDosVuelos(FlightPlanList planes)
        {
            InitializeComponent();
            this.Text = "Información de las aeronaves";

            vuelostabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            vuelostabla.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            vuelostabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            vuelostabla.RowHeadersVisible = false;
            vuelostabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            vuelostabla.MultiSelect = false;
            vuelostabla.ReadOnly = true;
            vuelostabla.AllowUserToAddRows = false;
            vuelostabla.AllowUserToDeleteRows = false;
            vuelostabla.AllowUserToResizeColumns = false;
            vuelostabla.AllowUserToResizeRows = false;
            vuelostabla.BorderStyle = BorderStyle.None;
            vuelostabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            vuelostabla.RowHeadersVisible = false;
            vuelostabla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            vuelostabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            vuelostabla.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            vuelostabla.ScrollBars = ScrollBars.None;
            vuelostabla.AutoSize = true;

            vuelostabla.Dock = DockStyle.None;
            vuelostabla.AutoSize = true;
            vuelostabla.AutoResizeColumns();
            vuelostabla.AutoResizeRows();

            this.ClientSize = new Size(
                vuelostabla.Width + 40,
                vuelostabla.Height + 60
            );

            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.listaPlanes = planes;

            vuelostabla.Columns.Add("telefonoCompania", "Teléfono compañía");
            vuelostabla.Columns.Add("emailCompania", "Email compañía");

            Gestion mi_base = new Gestion();
            mi_base.Iniciar();

            int i = 0;

            while (i < planes.GetNum())
            {
                vuelostabla.Rows.Add();

                vuelostabla.Rows[i].Cells[0].Value = planes.GetFlightPlan(i).GetId();
                vuelostabla.Rows[i].Cells[1].Value = planes.GetFlightPlan(i).GetOperador();
                vuelostabla.Rows[i].Cells[2].Value = Convert.ToInt32(planes.GetFlightPlan(i).GetActualPosition().GetX());
                vuelostabla.Rows[i].Cells[3].Value = Convert.ToInt32(planes.GetFlightPlan(i).GetActualPosition().GetY());
                vuelostabla.Rows[i].Cells[4].Value = planes.GetFlightPlan(i).GetFinalPosition().GetX();
                vuelostabla.Rows[i].Cells[5].Value = planes.GetFlightPlan(i).GetFinalPosition().GetY();
                vuelostabla.Rows[i].Cells[6].Value = planes.GetFlightPlan(i).GetVelocidad();
                Compañia compania = mi_base.DameCompania(planes.GetFlightPlan(i).GetOperador());
                if (compania != null)
                {
                    vuelostabla.Rows[i].Cells[7].Value = compania.GetTelefono();
                    vuelostabla.Rows[i].Cells[8].Value = compania.GetEmail();
                }
                else
                {
                    vuelostabla.Rows[i].Cells[7].Value = "No disponible";
                    vuelostabla.Rows[i].Cells[8].Value = "No disponible";
                }
                vuelostabla.ReadOnly = true;
                vuelostabla.AllowUserToAddRows = false;
                vuelostabla.AllowUserToDeleteRows = false;

                i = i + 1;
            }
            mi_base.Cerrar();
            foreach (DataGridViewColumn columna in vuelostabla.Columns)
            { columna.SortMode = DataGridViewColumnSortMode.NotSortable; }
            TemaOscuro oscuro = new TemaOscuro();
            oscuro.AplicarTemaOscuro(this);
        }

        private void button1_Click(object sender, EventArgs e)
        { Close(); }

        private void vuelostabla_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                int i = e.RowIndex;

                MostrarDistancia formulario = new MostrarDistancia(i, listaPlanes);
                formulario.ShowDialog();
                
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void InformaciónDosVuelos_Load(object sender, EventArgs e)
        {

        }
    }
}
