using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    // Añadimos una nueva clase para las compañías de vuelo
    public class Compañia
    {
        string nombre;
        string telefono;
        string email;

        public Compañia(string nombre, string telefono, string email)
        {
            this.nombre = nombre;
            this.telefono = telefono;
            this.email = email;
        }

        public string GetNombre() 
        { return this.nombre; }
        public string GetTelefono() 
        { return this.telefono; }
        public string GetEmail() 
        { return this.email; }
    }
}
