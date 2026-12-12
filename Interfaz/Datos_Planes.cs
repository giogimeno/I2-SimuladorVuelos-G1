using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interfaz
{
    public partial class Datos_Planes : Form
    {
        FlightPlanList listaPlanes = new FlightPlanList();
        Gestion mibase = new Gestion();
        public Datos_Planes()
        {
            InitializeComponent();
            TemaOscuro oscuro = new TemaOscuro();
            oscuro.AplicarTemaOscuro(this);
            
            mibase.Iniciar();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            try
            {
                string id = plan1Id.Text;
                string airline = airlineTB.Text;
                double x1 = Convert.ToDouble(plan1XInicio.Text);
                double y1 = Convert.ToDouble(plan1YInicio.Text);
                double x2 = Convert.ToDouble(plan1XFinal.Text);
                double y2 = Convert.ToDouble(plan1YFinal.Text);
                double v = Convert.ToDouble(plan1Vel.Text);

                FlightPlan plan = new FlightPlan(id, airline, x1, y1, x2, y2, v);

                int i = 0;
                List<Compañia> listaComp = new List<Compañia>();
                listaComp = mibase.GetCompañias();
                bool found = false;

                while (i < listaComp.Count)
                {
                    if (listaComp[i].GetNombre() == airline)
                    {
                        found = true;
                        break;
                    }
                    i++;
                }

                if (plan.GetActualPosition().GetX() == plan.GetFinalPosition().GetX() && plan.GetActualPosition().GetY() == plan.GetFinalPosition().GetY())
                {
                    MessageBox.Show(
                    "El plan de vuelo 1 tiene la misma posición inicial y final.\nPor favor, verifique la información e inténtelo de nuevo.",
                    "Atención - Error de Datos_Planes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                }

                else if (!found)
                {
                    MessageBox.Show(
                    "La compañía ingresada no existe en la base de datos.\nPor favor, verifique la información e inténtelo de nuevo.",
                    "Atención - Error de Datos_Planes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                }


                else
                {
                    listaPlanes.AddFlightPlan(plan);
                    MessageBox.Show("Plan de vuelo agregado correctamente.");
                    plan1Id.Text = "";
                    airlineTB.Text = "";
                    plan1XInicio.Text = "";
                    plan1YInicio.Text = "";
                    plan1XFinal.Text = "";
                    plan1YFinal.Text = "";
                    plan1Vel.Text = "";

                }

            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Por favor, ingrese valores numéricos válidos para las coordenadas y la velocidad.",
                    "Atención - Error de Datos_Planes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }


        }

        public FlightPlanList DamePlanes()
        {
            return listaPlanes;
        }

        private void autoRelleno_Click(object sender, EventArgs e)
        {
            plan1Id.Text = "A1";
            airlineTB.Text = "Aerolínea";
            plan1XInicio.Text = "100";
            plan1YInicio.Text = "100";
            plan1XFinal.Text = "300";
            plan1YFinal.Text = "300";
            plan1Vel.Text = "50";

        }

        private void Datos_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog selector = new OpenFileDialog();
            selector.Filter = "Archivos de texto (*.txt)|*.txt";
            selector.InitialDirectory = System.IO.Path.Combine(Application.StartupPath, "ejemplos");  
            selector.RestoreDirectory = true;

            int i = 1;

            if (selector.ShowDialog() == DialogResult.OK)
            {

                i = listaPlanes.CargarArchivo(selector.FileName);

            }

            if (i == 0)
            {
                MessageBox.Show("Planes cargados correctamente.");
                Close();
            }

            else if (i == -1)
            {
                MessageBox.Show("El archivo no se ha podido cargar:\n\n" + listaPlanes.GetErroresCarga(),
                                 "Archivo no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            else if (i == -2)
            {
                MessageBox.Show("Archivo no encotrado.");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
