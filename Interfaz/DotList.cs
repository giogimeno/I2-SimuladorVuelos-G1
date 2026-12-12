using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlightLib;

namespace Interfaz
{
    public class DotList
    {
        List<Dot> listaPuntos = new List<Dot>();

        public void AddDot(Dot dot)
        { this.listaPuntos.Add(dot); }

        public Dot GetDot(int i)
        { return this.listaPuntos[i]; }

        public int GetNum()
        { return this.listaPuntos.Count; }

        /// <summary>
        /// Actualiza todas las posiciones de los puntos mostrados en pantalla con la lista de los planes de vuelo dados.
        /// </summary>
        /// <param name="listaPlanes"></param>
        public void ActualizarPosiciones(FlightPlanList listaPlanes)
        {
            for (int i = 0; i < listaPlanes.GetNum(); i++)
            {
                Position pos = listaPlanes.GetFlightPlan(i).GetActualPosition();
                listaPuntos[i].SetPosition(pos); // EXCEPCION NO CONTROLADA. 
            }
        }

        public void Limpiar()
        {
            listaPuntos.Clear();
        }
    }
}
