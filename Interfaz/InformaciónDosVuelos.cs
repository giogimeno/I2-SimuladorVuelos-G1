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

            int i = 0;

            while (i < planes.GetNum())
            {
                vuelostabla.Rows.Add();

                vuelostabla.Rows[i].Cells[0].Value = planes.GetFlightPlan(i).GetId();
                vuelostabla.Rows[i].Cells[1].Value = Convert.ToInt32(planes.GetFlightPlan(i).GetActualPosition().GetX());
                vuelostabla.Rows[i].Cells[2].Value = Convert.ToInt32(planes.GetFlightPlan(i).GetActualPosition().GetY());
                vuelostabla.Rows[i].Cells[3].Value = planes.GetFlightPlan(i).GetFinalPosition().GetX();
                vuelostabla.Rows[i].Cells[4].Value = planes.GetFlightPlan(i).GetFinalPosition().GetY();
                vuelostabla.Rows[i].Cells[5].Value = planes.GetFlightPlan(i).GetVelocidad();
                vuelostabla.ReadOnly = true;
                vuelostabla.AllowUserToAddRows = false;
                vuelostabla.AllowUserToDeleteRows = false;

                i = i + 1;
            }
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
                FlightPlan fp1 = listaPlanes.GetFlightPlan(i);
                FlightPlan fp2;

                if (i == 0)
                { fp2 = listaPlanes.GetFlightPlan(1); }
                else
                { fp2 = listaPlanes.GetFlightPlan(0); }

                if (i != -1 && fp1 != null && fp2 != null)
                {
                    double distancia = fp1.Distancia(fp2);
                    MostrarDistancia formulario = new MostrarDistancia(distancia);
                    formulario.ShowDialog();
                }
            }
        }
    }
}
