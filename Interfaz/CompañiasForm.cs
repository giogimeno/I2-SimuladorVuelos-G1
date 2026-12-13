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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Interfaz
{
    public partial class CompañiasForm : Form
    {
        Gestion mi_base = new Gestion();
        public CompañiasForm()
        {
            InitializeComponent();
            mi_base.Iniciar();
            TemaOscuro oscuro = new TemaOscuro();
            oscuro.AplicarTemaOscuro(this);
            this.Text = "Gestor de Operadores";

            tabla.Columns.Add("nombre", "Compañía");
            tabla.Columns.Add("telefono", "Teléfono");
            tabla.Columns.Add("email", "Email");
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla.ReadOnly = true;
            tabla.AllowUserToAddRows = false;
            tabla.RowHeadersVisible = false;
            tabla.MultiSelect = false;
            tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            MostrarCompanias();

            toolTip1.SetToolTip(nombreBox,
    "Introduce el nombre de la compañía.");
            toolTip1.SetToolTip(telefonoBox,
    "Introduce el teléfono de la compañía.");
            toolTip1.SetToolTip(emailBox,
    "Introduce el email de la compañía.");

        }

        /// <summary>
        /// Vuelve a cargar la tabla con las compañías de la base de datos
        /// </summary>
        private void MostrarCompanias()
        {
            tabla.Rows.Clear();
            List<Compañia> lista = mi_base.GetCompañias();

            int i = 0;
            while (i < lista.Count)
            {
                tabla.Rows.Add(lista[i].GetNombre(), lista[i].GetTelefono(), lista[i].GetEmail());
                i++;
            }
        }

        // Botón para añadir una compañía
        private void añadirBtn_Click(object sender, EventArgs e)
        {
            string nombre = nombreBox.Text;
            string telefono = telefonoBox.Text;
            string email = emailBox.Text;

            if (nombre == "" || telefono == "" || email == "")
            {
                MessageBox.Show("Rellene todos los campos");
            }

            else
            {
                int resultado = mi_base.AddCompañia(nombre, telefono, email);

                if (resultado == 0)
                {
                    nombreBox.Text = "";
                    telefonoBox.Text = "";
                    emailBox.Text = "";
                    MostrarCompanias();
                }

                else if (resultado == -1)
                {
                    MessageBox.Show("Ya existe una compañía con ese nombre");
                }

                else
                {
                    MessageBox.Show("No se ha podido añadir la compañía");
                }
            }
        }

        private void borrarBtn_Click(object sender, EventArgs e)
        {
            if (tabla.CurrentRow == null)
            {
                MessageBox.Show("Seleccione primero una compañía de la tabla");
            }

            else
            {
                string nombre = Convert.ToString(tabla.CurrentRow.Cells[0].Value);

                DialogResult respuesta = MessageBox.Show("¿Seguro que desea borrar " + nombre + "?",
                                                         "Confirmar borrado", MessageBoxButtons.YesNo);
                if (respuesta == DialogResult.Yes)
                {
                    int resultado = mi_base.BorrarCompañia(nombre);

                    if (resultado == 0)
                    {
                        MostrarCompanias();
                    }
                    else
                    {
                        MessageBox.Show("No se ha podido borrar la compañía");
                    }
                }
            }
        }

        private void cerrarBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CompañiasForm_Load(object sender, EventArgs e)
        {

        }
    }
}
