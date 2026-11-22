using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    /// <summary>
    /// Clase unicamente para expresar el resultado de una prediccion de colisiones
    /// </summary>
    public class ResultadoPrediccionColisiones
    {
        public bool HayColision;
        public double Tiempo;         // Instante t de máxima aproximación (segundos)
        public double DistanciaMinima;  // Distancia física mínima a la que se cruzan

        public ResultadoPrediccionColisiones(double tiempo, double distanciaMinima, bool hayColision)
        {
            this.Tiempo = tiempo;
            this.DistanciaMinima = distanciaMinima;
            this.HayColision = hayColision;
        }

        // ==================================== SETS Y GETS ==================================== //
        public double GetTiempo()
        { return Tiempo; }

        public double GetDistanciaMinima()
        { return DistanciaMinima; }

        public bool GetHayColision()
        { return HayColision; } 
    }
}
