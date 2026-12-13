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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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
            this.Text = "Creación de un plan de vuelo";

            mibase.Iniciar();

            toolTip1.SetToolTip(airlineTB,
                "Introduce el nombre de la aerolínea u operador del vuelo.");

            toolTip1.SetToolTip(TBID,
                "Introduce el identificador del vuelo, por ejemplo VY1234.");

            toolTip1.SetToolTip(X0TB,
                "Introduce la coordenada X del punto inicial del vuelo.");

            toolTip1.SetToolTip(Y0TB,
                "Introduce la coordenada Y del punto inicial del vuelo.");

            toolTip1.SetToolTip(XFTB,
                "Introduce la coordenada X del destino del vuelo.");

            toolTip1.SetToolTip(YFTB,
                "Introduce la coordenada Y del destino del vuelo.");

            toolTip1.SetToolTip(VELTB,
                "Introduce la velocidad del vuelo.");

            toolTip1.SetToolTip(ACEPTARBTN,
                "Crea el plan de vuelo con los datos introducidos.");

            toolTip1.SetToolTip(AUTORRELLENARBTN,
                "Rellena automáticamente los campos del formulario.");

            toolTip1.SetToolTip(CARGARARCHIVOBTN,
                "Carga los datos del plan de vuelo desde un archivo.");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            try
            {
                string id = TBID.Text;
                string airline = airlineTB.Text;
                double x1 = Convert.ToDouble(X0TB.Text);
                double y1 = Convert.ToDouble(Y0TB.Text);
                double x2 = Convert.ToDouble(XFTB.Text);
                double y2 = Convert.ToDouble(YFTB.Text);
                double v = Convert.ToDouble(VELTB.Text);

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
                    TBID.Text = "";
                    airlineTB.Text = "";
                    X0TB.Text = "";
                    Y0TB.Text = "";
                    XFTB.Text = "";
                    YFTB.Text = "";
                    VELTB.Text = "";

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
            TBID.Text = "A1";
            airlineTB.Text = "Aerolínea";
            X0TB.Text = "100";
            Y0TB.Text = "100";
            XFTB.Text = "300";
            YFTB.Text = "300";
            VELTB.Text = "50";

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
