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
    public partial class MostrarDistancia : Form
    {
        int numPlan;
        FlightPlanList listaPlanes;
        public MostrarDistancia(int numPlan, FlightPlanList listaPlanes)
        {
            InitializeComponent();
            this.Text = "Distancia a aeronaves vecinas";

            this.numPlan = numPlan;
            this.listaPlanes = listaPlanes;
            TemaOscuro oscuro = new TemaOscuro();
            oscuro.AplicarTemaOscuro(this);
        }

        private void MostrarDistancia_Load(object sender, EventArgs e)
        {
            tituloLabel.Text = "Distancia entre el vuelo " + listaPlanes.GetFlightPlan(numPlan).GetId() + " y otros vuelos";
            
            if (listaPlanes.GetNum() == 1)
            {
                MessageBox.Show("No hay otros vuelos para calcular la distancia");
            }
            else
            {
                distanciaGrid.Columns.Add("columna1", "Plan");
                distanciaGrid.Columns.Add("columna2", "Distancia");

                for (int i = 0; i < listaPlanes.GetNum(); i++)
                {
                    if (i != numPlan)
                    {
                        FlightPlan fp1 = listaPlanes.GetFlightPlan(numPlan);
                        FlightPlan fp2 = listaPlanes.GetFlightPlan(i);
                        double distancia = fp1.Distancia(fp2);
                        distanciaGrid.Rows.Add(fp2.GetId(), Convert.ToString(Convert.ToInt32(distancia)));
                    }
                }

                distanciaGrid.RowHeadersVisible = false;

                foreach (DataGridViewColumn columna in distanciaGrid.Columns)
                { columna.SortMode = DataGridViewColumnSortMode.NotSortable; }

                distanciaGrid.AllowUserToAddRows = false;
                distanciaGrid.AllowUserToResizeRows = false;
                distanciaGrid.AllowUserToResizeColumns = false;
                distanciaGrid.BorderStyle = BorderStyle.None;
                distanciaGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

                distanciaGrid.AutoSize = true;
                distanciaGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                distanciaGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                distanciaGrid.ScrollBars = ScrollBars.None;

                this.AutoSize = true;
                this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                this.StartPosition = FormStartPosition.CenterScreen;
            }
        }

        private void tituloLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
