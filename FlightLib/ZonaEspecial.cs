using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{

    using System.Collections.Generic;

    namespace FlightLib
    {
        public class ZonaEspecial
        {
            // Atributs
            string nombre;
            string tipo;
            List<Position> puntos;
            bool activa;

            // Constructor
            public ZonaEspecial(string nombre, string tipo)
            {
                this.nombre = nombre;
                this.tipo = tipo;
                this.puntos = new List<Position>();
                this.activa = true;
            }

            // Afegir un punt al perímetre
            public void AñadirPunto(Position punto)
            {
                puntos.Add(punto);
            }

            // Getters
            public string GetNombre()
            {
                return nombre;
            }

            public string GetTipo()
            {
                return tipo;
            }

            public List<Position> GetPuntos()
            {
                return puntos;
            }

            public bool GetActiva()
            {
                return activa;
            }

            // Activar o desactivar zona
            public void SetActiva(bool activa)
            {
                this.activa = activa;
            }

            // Comprobar si un punto està dentro
            public bool ContienePunto(Position posicion)
            {
                if (puntos.Count < 3)
                {
                    return false;
                }

                bool dentro = false;
                int j = puntos.Count - 1;

                for (int i = 0; i < puntos.Count; i++)
                {
                    double xi = puntos[i].GetX();
                    double yi = puntos[i].GetY();

                    double xj = puntos[j].GetX();
                    double yj = puntos[j].GetY();

                    if ((yi > posicion.GetY()) != (yj > posicion.GetY()) &&
                        posicion.GetX() < (xj - xi) * (posicion.GetY() - yi) / (yj - yi) + xi)
                    {
                        dentro = !dentro;
                    }

                    j = i;
                }

                return dentro;
            }
        }
    }

}
