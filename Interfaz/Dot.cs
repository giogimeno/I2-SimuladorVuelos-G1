using FlightLib;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interfaz
{
    public class Dot
    {
        PictureBox newpic;
        int size;
        FlightPlan planvuelo;

        /// <summary>
        /// Constructor del punto, que representa a un plan de vuelo en la pantalla del simulador
        /// </summary>
        /// <param name="pos"></param>
        /// <param name="size"></param>
        /// <param name="planvuelo"></param>
        public Dot(Position pos, int size, FlightPlan planvuelo)  //el dot también tiene que recibir el flightplan del avión que representa
        {
            this.size = size;
            double posx = pos.GetX();
            int x = Convert.ToInt32(posx);
            double posy = pos.GetY();
            int y = Convert.ToInt32(posy);

            int x_centro = x - size / 2;    // Ajustar la posición para centrar el punto
            int y_centro = y - size / 2;

            newpic = new PictureBox();
            newpic.Size = new Size(size, size);
            newpic.BackColor = Color.Red;
            newpic.Location = new Point(x_centro, y_centro);

            newpic.Click += new System.EventHandler(evento);
            this.planvuelo = planvuelo;

        }

        /// <summary>
        /// Llama al formulario de Información del Plan de Vuelo
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void evento(object sender, EventArgs e)
        {
            InformacionAvion form = new InformacionAvion(planvuelo);
            form.ShowDialog();
        }

        /// <summary>
        /// Actualiza la posicion del punto a la posicion dada
        /// </summary>
        /// <param name="pos"></param>
        public void SetPosition(Position pos)
        {
            try
            {
                double posx = pos.GetX();
                int x = Convert.ToInt32(posx);
                double posy = pos.GetY();
                int y = Convert.ToInt32(posy);

                int x_centro = x - this.size / 2;    // Ajustar la posición para centrar el punto
                int y_centro = y - this.size / 2;

                newpic.Location = new Point(x_centro, y_centro);
            }
            catch (OverflowException)
            {
                MessageBox.Show(
                "Existe un error en la asignación de posición.\nPor favor, verifique la información e inténtelo de nuevo.",
                "Atención - Error de Datos_Planes",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            }
            
        }
    }
}
