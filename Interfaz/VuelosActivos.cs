using FlightLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interfaz
{
    /// <summary>
    /// Ventana con la lista de los vuelos activos (los que todavía no han llegado a su destino).
    /// Al elegir uno se muestran todos sus datos: posición, velocidad, compañía, teléfono y email.
    /// Está hecha solo con código (no tiene diseñador).
    /// </summary>
    public class VuelosActivos : Form
    {
        FlightPlanList listaPlanes;
        FlightPlan seleccionado = null;
        bool rellenando = false;
        string telefono = "No disponible";
        string email = "No disponible";

        Label titulo = new Label();
        Label subtitulo = new Label();
        ListView listaVuelos = new ListView();
        ListView datos = new ListView();

        Color colorFondo = Color.FromArgb(20, 25, 35);
        Color colorControl = Color.FromArgb(40, 50, 70);
        
        public VuelosActivos(FlightPlanList listaPlanes)
        {
            this.listaPlanes = listaPlanes;

            this.Text = "Vuelos activos";
            this.ClientSize = new Size(470, 560);
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = colorFondo;
            this.ForeColor = Color.White;

            titulo.Location = new Point(10, 10);
            titulo.Size = new Size(450, 24);
            titulo.Font = new Font("Arial", 11, FontStyle.Bold);

            subtitulo.Location = new Point(10, 270);
            subtitulo.Size = new Size(450, 22);
            subtitulo.Font = new Font("Arial", 10, FontStyle.Bold);
            subtitulo.Text = "Datos del vuelo seleccionado";

            PrepararLista(listaVuelos, 10, 40, 450, 220);
            listaVuelos.Columns.Add("Vuelo", 70);
            listaVuelos.Columns.Add("Operador", 110);
            listaVuelos.Columns.Add("Velocidad", 75);
            listaVuelos.Columns.Add("Posición", 170);
            listaVuelos.SelectedIndexChanged += new EventHandler(listaVuelos_SelectedIndexChanged);

            PrepararLista(datos, 10, 296, 450, 254);
            datos.Columns.Add("Dato", 150);
            datos.Columns.Add("Valor", 270);

            this.Controls.Add(titulo);
            this.Controls.Add(listaVuelos);
            this.Controls.Add(subtitulo);
            this.Controls.Add(datos);

            Actualizar();
        }

        // Ajustes que comparten las dos listas
        private void PrepararLista(ListView lista, int x, int y, int ancho, int alto)
        {
            lista.Location = new Point(x, y);
            lista.Size = new Size(ancho, alto);
            lista.View = View.Details;
            lista.FullRowSelect = true;
            lista.GridLines = true;
            lista.MultiSelect = false;
            lista.HideSelection = false;
            lista.HeaderStyle = ColumnHeaderStyle.Nonclickable;   // las cabeceras no hacen nada
            lista.BackColor = colorControl;
            lista.ForeColor = Color.White;
        }

        // Un vuelo está activo mientras no haya llegado a su destino
        private static bool EstaActivo(FlightPlan plan)
        {
            return plan.GetActualPosition().Distancia(plan.GetFinalPosition()) > 0.000001;
        }

        /// <summary>
        /// Vuelve a rellenar la lista con los vuelos activos y refresca los datos del seleccionado.
        /// El Simulador lo llama después de cada movimiento.
        /// </summary>
        public void Actualizar()
        {
            bool seguiaExistiendo = false;
            int activos = 0;

            rellenando = true;
            listaVuelos.BeginUpdate();
            listaVuelos.Items.Clear();

            int i = 0;
            while (i < listaPlanes.GetNum())
            {
                FlightPlan plan = listaPlanes.GetFlightPlan(i);
                if (plan == seleccionado)
                { seguiaExistiendo = true; }

                if (EstaActivo(plan))
                {
                    activos++;
                    Position pos = plan.GetActualPosition();

                    ListViewItem fila = new ListViewItem(plan.GetId());
                    fila.SubItems.Add(plan.GetOperador());
                    fila.SubItems.Add(Convert.ToInt32(plan.GetVelocidad()).ToString());
                    fila.SubItems.Add("(" + Convert.ToInt32(pos.GetX()) + ", " + Convert.ToInt32(pos.GetY()) + ")");
                    fila.Tag = plan;
                    listaVuelos.Items.Add(fila);

                    if (plan == seleccionado)
                    { fila.Selected = true; }
                }
                i++;
            }

            listaVuelos.EndUpdate();
            rellenando = false;

            // Si se ha cargado otra simulación, el vuelo seleccionado ya no existe
            if (!seguiaExistiendo)
            { seleccionado = null; }

            titulo.Text = "Vuelos activos: " + activos + " de " + listaPlanes.GetNum();
            MostrarDatos();
        }

        /// <summary>
        /// Elige un vuelo desde fuera (por ejemplo al hacer clic en el avión del radar)
        /// </summary>
        public void Seleccionar(FlightPlan plan)
        {
            seleccionado = plan;
            BuscarContacto();
            Actualizar();
        }

        private void listaVuelos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rellenando || listaVuelos.SelectedItems.Count == 0)
            { return; }

            seleccionado = (FlightPlan)listaVuelos.SelectedItems[0].Tag;
            BuscarContacto();
            MostrarDatos();
        }

        // Teléfono y email de la compañía del vuelo seleccionado, sacados de la base de datos
        private void BuscarContacto()
        {
            telefono = "No disponible";
            email = "No disponible";
            if (seleccionado == null)
            { return; }

            try
            {
                Gestion mi_base = new Gestion();
                mi_base.Iniciar();
                Compañia compania = mi_base.DameCompania(seleccionado.GetOperador());
                mi_base.Cerrar();

                if (compania != null)
                {
                    telefono = compania.GetTelefono();
                    email = compania.GetEmail();
                }
            }
            catch (Exception)
            {
                // si no se puede abrir la base de datos se deja "No disponible"
            }
        }

        // Rellena la tabla de abajo con todos los datos del vuelo seleccionado
        private void MostrarDatos()
        {
            datos.Items.Clear();

            if (seleccionado == null)
            {
                AnadirDato("", "Pulsa un vuelo de la lista");
                return;
            }

            Position actual = seleccionado.GetActualPosition();
            Position destino = seleccionado.GetFinalPosition();
            bool activo = EstaActivo(seleccionado);

            AnadirDato("Identificador", seleccionado.GetId());
            AnadirDato("Compañía", seleccionado.GetOperador());
            AnadirDato("Teléfono", telefono);
            AnadirDato("Email", email);
            AnadirDato("Velocidad", Math.Round(seleccionado.GetVelocidad(), 1).ToString());
            AnadirDato("Posición actual", "(" + Math.Round(actual.GetX(), 1) + ", " + Math.Round(actual.GetY(), 1) + ")");
            AnadirDato("Destino", "(" + Math.Round(destino.GetX(), 1) + ", " + Math.Round(destino.GetY(), 1) + ")");

            if (activo)
            {
                double minutos = actual.Distancia(destino) / seleccionado.GetVelocidad() * 60;
                AnadirDato("Estado", "En vuelo");
                AnadirDato("Llegada en", Math.Round(minutos, 1) + " min");
            }
            else
            {
                AnadirDato("Estado", "Ha llegado a su destino");
            }
        }

        private void AnadirDato(string nombre, string valor)
        {
            ListViewItem fila = new ListViewItem(nombre);
            fila.SubItems.Add(valor);
            datos.Items.Add(fila);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // VuelosActivos
            // 
            this.ClientSize = new System.Drawing.Size(615, 583);
            this.Name = "VuelosActivos";
            this.ResumeLayout(false);

        }
    }
}
