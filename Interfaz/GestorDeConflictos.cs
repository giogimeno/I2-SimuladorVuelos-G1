using FlightLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interfaz
{
    /// <summary>
    /// GestorDeConflictos usa la librería FlightLib para gestionar los conflictos de colisión entre aviones.
    /// En esta clase NO se realizan cálculos. 
    /// </summary>
    public class GestorDeConflictos
    {
        private FlightPlanList listaPlanes;

        public GestorDeConflictos(FlightPlanList listaPlanes)
        {
            this.listaPlanes = listaPlanes;
        }

        /// <summary>
        /// Gestiona todos los conflictos y guia al usuario en la resolucion de estos
        /// </summary>
        public void GestionarConflictos()
        {
            if (!listaPlanes.ExisteConflictoConCualquiera())
            {
                return;
            }

            List<string> parejas = listaPlanes.ObtenerParejasEnConflicto();
            string textoParejas = "";
            for (int i = 0; i < parejas.Count && i < 10; i++)
            {
                textoParejas = textoParejas + "\n  - " + parejas[i];
            }
            if (parejas.Count > 10)
            {
                textoParejas = textoParejas + "\n  ... y " + (parejas.Count - 10) + " más";
            }

            DialogResult respuesta = MessageBox.Show(
                "¡Colisión detectada en las trayectorias actuales!\n¿Desea intentar resolver el conflicto automáticamente ajustando velocidades?",
                "Aviso de Conflicto",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (respuesta == DialogResult.Yes)
            {
                // Guardamos las velocidades antes de resolver para saber qué vuelos han cambiado
                List<double> velocidadesAntes = new List<double>();
                for (int i = 0; i < listaPlanes.GetNum(); i++)
                {
                    velocidadesAntes.Add(listaPlanes.GetFlightPlan(i).GetVelocidad());
                }

                int conflictosRestantes = listaPlanes.IntentarResolverConflictos();

                // Texto con los vuelos cuya velocidad ha cambiado
                string textoCambios = "";
                for (int i = 0; i < listaPlanes.GetNum(); i++)
                {
                    FlightPlan plan = listaPlanes.GetFlightPlan(i);
                    if (plan.GetVelocidad() != velocidadesAntes[i])
                    {
                        textoCambios = textoCambios + "\n  - Vuelo " + plan.GetId() + ": " +
                                       velocidadesAntes[i].ToString("F2") + " -> " + plan.GetVelocidad().ToString("F2");
                    }
                }

                if (conflictosRestantes == 0)
                {
                    DialogResult R = MessageBox.Show(
                        "Todos los conflictos han sido resueltos.\n" +
                        "Velocidades modificadas:" + textoCambios + "\n¿Quiere exportar un informe con los cambios?",
                        "Conflictos Resueltos",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );
                    if (R == DialogResult.Yes) // escribimos el archivo de cambios
                    { EscribirReporteCambiosVelocidad(velocidadesAntes); }
                }

                else if (textoCambios != "")
                {
                    DialogResult W = MessageBox.Show(
                        "Se han reducido los conflictos, pero siguen " + conflictosRestantes + " pareja(s) en conflicto.\n" +
                        "Velocidades modificadas:" + textoCambios + "\n¿Quiere exportar un informe con los cambios?",
                        "Resuelto parcialmente",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );
                    if (W == DialogResult.Yes) // escribimos el archivo de cambios
                    { EscribirReporteCambiosVelocidad(velocidadesAntes); }
                }
                else
                {
                    MessageBox.Show(
                        "No se ha encontrado una solución de velocidad dentro de los márgenes seguros (50% - 150%).\n" +
                        "Se mantienen las velocidades originales.",
                        "No se pudo resolver",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
        }
        public void EscribirReporteCambiosVelocidad(List<double> velocidadesAntes)
        {
            try
            {
                StringBuilder informe = new StringBuilder();
                int z = 0;
                Gestion db = new Gestion();
                db.Iniciar();

                informe.AppendLine("Enaire, Ctra. B-210, km. 2,6, 08850, Barcelona");
                informe.AppendLine("BARCELONA ACC ENR");

                informe.AppendLine("========================================");
                informe.AppendLine("     INFORME DE CAMBIOS DE VELOCIDAD    ");
                informe.AppendLine("========================================");
                informe.AppendLine("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                informe.AppendLine();
                informe.AppendLine("Vuelos modificados durante la resolución de conflictos:");
                informe.AppendLine();

                while (z < listaPlanes.GetNum())
                {
                    FlightPlan plan = listaPlanes.GetFlightPlan(z);

                    if (plan.GetVelocidad() != velocidadesAntes[z])
                    {
                        Compañia compania = db.DameCompania(plan.GetOperador());

                        string telefono = compania == null
                            ? "No disponible"
                            : compania.GetTelefono();

                        string email = compania == null
                            ? "No disponible"
                            : compania.GetEmail();

                        informe.AppendLine("========================================");
                        informe.AppendLine("ID:       " + plan.GetId());
                        informe.AppendLine("Operador: " + plan.GetOperador());
                        informe.AppendLine("Teléfono: " + telefono);
                        informe.AppendLine("Email:    " + email);
                        informe.AppendLine(
                            "Velocidad anterior: " + velocidadesAntes[z]
                            + " | Velocidad nueva: " + plan.GetVelocidad());
                        informe.AppendLine("========================================");
                        informe.AppendLine();
                    }

                    z++;
                }

                using (SaveFileDialog dialogo = new SaveFileDialog()) // Guardamos el Informe generado
                {
                    dialogo.Filter = "Archivo de texto (*.txt)|*.txt";
                    dialogo.FileName = "InformeCambiosVelocidad.txt";

                    if (dialogo.ShowDialog() == DialogResult.OK)
                    {
                        System.IO.File.WriteAllText(dialogo.FileName, informe.ToString());
                        MessageBox.Show(
                        "Informe exportado correctamente.",
                        "Informe de cambios exportado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    }
                }
                db.Cerrar();
            }

            catch
            { MessageBox.Show("No se ha podido generar el informe de cambios."); }
        }
    }
}
