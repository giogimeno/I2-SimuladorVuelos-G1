using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class Position
    {
        // Atributos 
        double x;
        double y; 


        // ==================================== CONSTRUCTORES ==================================== //
        public Position(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        // ==================================== SETS Y GETS ==================================== //
        public double GetX()
        { return x; }

        public double GetY()
        { return y; }

        // ==================================== DISTANCIA ==================================== //
        public double Distancia(Position b) 
        {
            double resultado = Math.Sqrt((x - b.x) * (x - b.x) + (y - b.y) * (y - b.y));
            return resultado;
        }

    }
    
}
