using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    /// <summary>
    /// Clase dedicada a hacer las peticiones en red del consultor de METAR.
    /// </summary>
    public class ConsultaMETAR_red
    {
        public string ObtenerMETAR(string codigoICAO)
        {
            if (codigoICAO == null)
            {
                throw new ArgumentException("Introduce un código ICAO.");
            }

            string codigo = codigoICAO.Trim().ToUpperInvariant();

            if (codigo.Length != 4)
            {
                throw new ArgumentException(
                    "El código ICAO debe tener cuatro caracteres.");
            }

            for (int i = 0; i < codigo.Length; i++)
            {
                char caracter = codigo[i];

                bool esLetra =
                    (caracter >= 'A' && caracter <= 'Z');

                bool esNumero =
                    (caracter >= '0' && caracter <= '9');

                if (!esLetra && !esNumero)
                {
                    throw new ArgumentException(
                        "El código ICAO solo puede tener letras y números.");
                }
            }

            string url =
                "https://aviationweather.gov/api/site/metar?ids="
                + codigo
                + "&format=raw";

            HttpWebRequest solicitud =
                (HttpWebRequest)WebRequest.Create(url);

            solicitud.Method = "GET";
            solicitud.UserAgent = "SimuladorEspacioAereo/1.0";
            solicitud.Timeout = 15000;

            using (HttpWebResponse respuesta =
                   (HttpWebResponse)solicitud.GetResponse())
            {
                if (respuesta.StatusCode == HttpStatusCode.NoContent)
                {
                    return "";
                }

                using (StreamReader lector =
                       new StreamReader(respuesta.GetResponseStream()))
                {
                    return lector.ReadToEnd().Trim();
                }
            }
        }
    }
}
