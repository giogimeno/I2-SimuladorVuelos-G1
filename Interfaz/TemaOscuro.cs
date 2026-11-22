
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Interfaz
{
    /// <summary>
    /// Clase para gestionar el tema oscuro de toda la aplicación
    /// </summary>
    public class TemaOscuro
    {
        Color fondo = Color.FromArgb(20, 25, 35);
        Color fondoControl = Color.FromArgb(40, 50, 70);
        Color texto = Color.White;
        Color seleccion = Color.FromArgb(60, 90, 140);

        public void AplicarTemaOscuro(Form form)
        {
            form.BackColor = fondo;
            form.ForeColor = texto;

            foreach (Control c in form.Controls)
            {
                if (c is DataGridView)
                {
                    PonerTablaOscura((DataGridView)c);
                }
                else if (c is MenuStrip)
                {
                    PonerMenuOscuro((MenuStrip)c);
                }
                else
                {
                    c.BackColor = fondoControl;
                    c.ForeColor = texto;
                }
            }
        }

        private void PonerMenuOscuro(MenuStrip menu)
        {
            menu.BackColor = fondoControl;
            menu.ForeColor = texto;

            foreach (ToolStripMenuItem opcion in menu.Items)
            {
                opcion.BackColor = fondoControl;
                opcion.ForeColor = texto;

                foreach (ToolStripMenuItem subopcion in opcion.DropDownItems)
                {
                    subopcion.BackColor = fondoControl;
                    subopcion.ForeColor = texto;
                }
            }
        }

        private void PonerTablaOscura(DataGridView t)
        {
            t.EnableHeadersVisualStyles = false;

            t.BackgroundColor = fondo;
            t.GridColor = fondoControl;

            t.DefaultCellStyle.BackColor = fondo;
            t.DefaultCellStyle.ForeColor = texto;

            t.DefaultCellStyle.SelectionBackColor = seleccion;
            t.DefaultCellStyle.SelectionForeColor = texto;

            t.ColumnHeadersDefaultCellStyle.BackColor = fondoControl;
            t.ColumnHeadersDefaultCellStyle.ForeColor = texto;

            t.RowHeadersDefaultCellStyle.BackColor = fondoControl;
            t.RowHeadersDefaultCellStyle.ForeColor = texto;

            t.AlternatingRowsDefaultCellStyle.BackColor = fondoControl;
            t.AlternatingRowsDefaultCellStyle.ForeColor = texto;
        }
    }
}
