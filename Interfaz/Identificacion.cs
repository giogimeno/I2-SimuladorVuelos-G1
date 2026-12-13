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
    public partial class Identificacion : Form
    {
        Gestion mi_base = new Gestion();
        int result = -1;
        public Identificacion()
        {
            InitializeComponent();
            mi_base.Iniciar();
            TemaOscuro oscuro = new TemaOscuro();
            oscuro.AplicarTemaOscuro(this);
            this.Text = "Identificación de usuarios";

            toolTip1.SetToolTip(usuarioBox,
                "Introduce el nombre de usuario.");

            toolTip1.SetToolTip(contraseñaBox,
                "Introduce la contraseña.");
        }

        private void inciarSesionBtn_Click(object sender, EventArgs e)
        {
            string username = usuarioBox.Text;
            string password = contraseñaBox.Text;

            if (username == "" || password == "")  // si están vacíos los campos de usuario o contraseña
            {
                MessageBox.Show("Introduzca usuario y contraseña");  
            }

            else
            {
                int resultado = mi_base.EncontrarCuenta(username, password);

                if (resultado == 0)  // si encuentra la cuenta
                {
                    mi_base.Cerrar();
                    result = 0;
                    Close();
                }

                else
                {
                    int existe = mi_base.EncontrarUsername(username);

                    if (existe == -1)  // si el usuario no existe le damos la opción de registrarse
                    {
                        DialogResult respuesta = MessageBox.Show("Este usuario no existe. ¿Desea registrarlo?",
                                                                 "Usuario no registrado", MessageBoxButtons.YesNo);
                        if (respuesta == DialogResult.Yes)
                        {
                            RegistroForm registro = new RegistroForm();
                            registro.RellenarDatos(username, password);
                            registro.ShowDialog();
                        }
                    }

                    else
                    {
                        MessageBox.Show("Contraseña incorrecta");
                    }
                }
            }
        }

        private void registroBtn_Click(object sender, EventArgs e)
        {
            RegistroForm registro = new RegistroForm();
            registro.ShowDialog();
        }

        private void autorrellenoBtn_Click(object sender, EventArgs e)
        {
            usuarioBox.Text = "claudia.allende";
            contraseñaBox.Text = "claudiaisthebest";
        }

        public int GetResult()
        {
            return result;
        }

        private void Identificacion_Load(object sender, EventArgs e)
        {

        }
    }
}
