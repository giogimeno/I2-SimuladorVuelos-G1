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
    public partial class METEO : Form
    {
        public METEO()
        {
            InitializeComponent();
            TemaOscuro oscuro = new TemaOscuro();
            oscuro.AplicarTemaOscuro(this);
            this.Text = "Consulta METAR";

            TimerHora.Interval = 1000;
            TimerHora.Start();

            toolTip1.SetToolTip(TBICAO,
                "Introduce el código ICAO de cuatro letras de una estación, por ejemplo LEBL para Barcelona.");

            toolTip1.SetToolTip(ConsultaBTN,
                "Consulta el METAR correspondiente al código ICAO introducido.");

            toolTip1.SetToolTip(TBRAWMETAR,
                "Muestra el METAR original recibido de la estación, codificado según el formato aeronáutico.");

            toolTip1.SetToolTip(TBWIND,
                "Muestra la dirección y velocidad del viento y, si se informa, sus rachas.");

            toolTip1.SetToolTip(TBRVR,
                "Muestra la visibilidad y, si está disponible, el alcance visual en pista (RVR).");

            toolTip1.SetToolTip(TBPHEN,
                "Describe fenómenos meteorológicos actuales, como lluvia, nieve, niebla o tormentas.");

            toolTip1.SetToolTip(TBCLOUD,
                "Describe la cantidad y altura de las capas de nubes indicadas en el METAR.");

            toolTip1.SetToolTip(TBTEMP_PROC,
                "Muestra la temperatura del aire y el punto de rocío en grados Celsius.");

            toolTip1.SetToolTip(TBQNH,
                "Muestra la presión atmosférica indicada en el METAR, normalmente en hectopascales (hPa).");

            toolTip1.SetToolTip(TBObs,
                "Muestra observaciones adicionales del METAR que no aparecen en los demás campos.");

            toolTip1.SetToolTip(LabelInfo,
                "El código ICAO identifica la estación meteorológica que quieres consultar.");

            toolTip1.SetToolTip(LabelTitulo,
                "Esta pantalla permite consultar y leer la información meteorológica de una estación a partir de su METAR.");

            toolTip1.SetToolTip(LabelHora,
                "Muestra la fecha y hora local del equipo.");

        }

        private void ConsultaBTN_Click(object sender, EventArgs e)
        {
            string codigoICAO = TBICAO.Text.Trim().ToUpperInvariant();
            try
            {
                if (codigoICAO == null || codigoICAO == "")
                {
                    MessageBox.Show(
                        "Por favor, ingrese un código ICAO válido.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                else
                {
                    ConsultaMETAR_red consulta = new ConsultaMETAR_red();
                    string raw_metar = consulta.ObtenerMETAR(codigoICAO);

                    TBRAWMETAR.Text = raw_metar;

                    RellenarCamposMETAR(raw_metar);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Se ha producido un error al obtener el METAR: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TimerHora_Tick(object sender, EventArgs e)
        {
            LabelHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void RellenarCamposMETAR(string raw_metar)
        {
            string[] partes = raw_metar.ToUpper().Split(
                new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            string viento = "No indicado";
            string visibilidad = "No indicada";
            string fenomenos = "Ninguno indicado";
            string nubes = "No indicadas";
            string temperatura = "No indicada";
            string qnh = "No indicado";
            string observaciones = "";

            for (int i = 0; i < partes.Length; i++)
            {
                string grupo = partes[i];

                if (grupo == "CAVOK")
                {
                    visibilidad = "Visibilidad de 10 km o más; sin nubes significativas ni fenómenos meteorológicos relevantes.";
                }
                else if (EsGrupoViento(grupo))
                {
                    viento = DescodificarViento(grupo);
                }
                else if (EsVisibilidad(grupo))
                {
                    visibilidad = DescodificarVisibilidad(grupo);
                }
                else if (EsGrupoRVR(grupo))
                {
                    string rvr = DescodificarRVR(grupo);

                    if (visibilidad == "No indicada")
                        visibilidad = rvr;
                    else
                        visibilidad += " " + rvr;
                }
                else if (EsGrupoFenomeno(grupo))
                {
                    if (fenomenos == "Ninguno indicado")
                        fenomenos = "";

                    if (fenomenos.Length > 0)
                        fenomenos += "; ";

                    fenomenos += DescodificarFenomeno(grupo);
                }
                else if (EsGrupoNubes(grupo))
                {
                    if (nubes == "No indicadas")
                        nubes = "";
                    else
                        nubes += "; ";

                    nubes += DescodificarNubes(grupo);
                }
                else if (EsTemperatura(grupo))
                {
                    temperatura = DescodificarTemperatura(grupo);
                }
                else if (grupo.StartsWith("Q") && grupo.Length == 5)
                {
                    qnh = "Presión al nivel del mar: " + grupo.Substring(1) + " hPa.";
                }
                else if (grupo.StartsWith("A") && grupo.Length == 5)
                {
                    int pulgadas;
                    if (int.TryParse(grupo.Substring(1), out pulgadas))
                    {
                        double valor = pulgadas / 100.0;
                        qnh = "Altímetro: " + valor.ToString("0.00") + " inHg.";
                    }
                }
                else if (grupo == "RMK")
                {
                    for (int j = i + 1; j < partes.Length; j++)
                    {
                        if (observaciones.Length > 0)
                            observaciones += " ";

                        observaciones += partes[j];
                    }

                    break;
                }
            }

            TBWIND.Text = viento;
            TBRVR.Text = visibilidad;
            TBPHEN.Text = fenomenos;
            TBCLOUD.Text = nubes;
            TBTEMP_PROC.Text = temperatura;
            TBQNH.Text = qnh;
            TBObs.Text = observaciones.Length == 0
                ? "Sin observaciones adicionales."
                : observaciones;
        }

        private bool EsGrupoViento(string grupo)
        {
            if (grupo.Length < 7)
                return false;

            if (grupo.Substring(0, 3) == "VRB")
                return grupo.EndsWith("KT") || grupo.EndsWith("MPS");

            for (int i = 0; i < 3; i++)
            {
                if (!char.IsDigit(grupo[i]))
                    return false;
            }

            return grupo.EndsWith("KT") || grupo.EndsWith("MPS");
        }

        private string DescodificarViento(string grupo)
        {
            string direccion;
            string velocidadTexto;
            string unidad;

            if (grupo.Substring(0, 3) == "VRB")
            {
                direccion = "dirección variable";
            }
            else
            {
                direccion = "desde " + grupo.Substring(0, 3) + "°";
            }

            int posicionG = grupo.IndexOf('G');
            int posicionUnidad = grupo.EndsWith("KT")
                ? grupo.Length - 2
                : grupo.Length - 3;

            if (posicionG >= 0)
            {
                velocidadTexto = grupo.Substring(3, posicionG - 3);
                string racha = grupo.Substring(posicionG + 1, posicionUnidad - posicionG - 1);
                unidad = grupo.EndsWith("KT") ? "nudos" : "m/s";

                return "Viento " + direccion + ", " + velocidadTexto + " " + unidad
                    + ", con rachas de " + racha + " " + unidad + ".";
            }

            velocidadTexto = grupo.Substring(3, posicionUnidad - 3);
            unidad = grupo.EndsWith("KT") ? "nudos" : "m/s";

            return "Viento " + direccion + ", " + velocidadTexto + " " + unidad + ".";
        }

        private bool EsVisibilidad(string grupo)
        {
            if (grupo == "9999")
                return true;

            if (grupo.Length != 4)
                return false;

            for (int i = 0; i < grupo.Length; i++)
            {
                if (!char.IsDigit(grupo[i]))
                    return false;
            }

            return true;
        }

        private string DescodificarVisibilidad(string grupo)
        {
            if (grupo == "9999")
                return "Visibilidad de 10 km o más.";

            int metros;
            if (int.TryParse(grupo, out metros))
            {
                if (metros >= 1000)
                    return "Visibilidad aproximada de " + (metros / 1000.0).ToString("0.#") + " km.";

                return "Visibilidad de " + metros + " m.";
            }

            return grupo;
        }

        private bool EsGrupoRVR(string grupo)
        {
            return grupo.StartsWith("R")
                && grupo.Contains("/")
                && grupo.Length >= 7;
        }

        private string DescodificarRVR(string grupo)
        {
            string pista = grupo.Substring(1, 2);
            int barra = grupo.IndexOf('/');
            string alcance = grupo.Substring(barra + 1);

            string tendencia = "";

            if (alcance.EndsWith("U"))
            {
                tendencia = " y está mejorando";
                alcance = alcance.Substring(0, alcance.Length - 1);
            }
            else if (alcance.EndsWith("D"))
            {
                tendencia = " y está empeorando";
                alcance = alcance.Substring(0, alcance.Length - 1);
            }
            else if (alcance.EndsWith("N"))
            {
                tendencia = " y se mantiene estable";
                alcance = alcance.Substring(0, alcance.Length - 1);
            }

            return "Alcance visual en pista " + pista + ": " + alcance + " m" + tendencia + ".";
        }

        private bool EsGrupoFenomeno(string grupo)
        {
            if (grupo == "METAR" || grupo == "SPECI" || grupo == "AUTO" || grupo == "COR")
                return false;

            // Los grupos de fenómeno METAR son cortos; el código ICAO tiene 4 letras.
            if (grupo.Length == 4 && EsTodoLetras(grupo))
                return false;

            string texto = grupo;

            if (texto.StartsWith("-") || texto.StartsWith("+"))
                texto = texto.Substring(1);

            if (texto.StartsWith("VC"))
                texto = texto.Substring(2);

            string[] codigos = {
                "DZ", "RA", "SN", "SG", "IC", "PL", "GR", "GS", "UP",
                "BR", "FG", "FU", "VA", "DU", "SA", "HZ", "PY",
                "PO", "SQ", "FC", "SS", "DS", "SH", "TS", "FZ"
            };

            for (int i = 0; i < codigos.Length; i++)
            {
                if (texto.Contains(codigos[i]))
                    return true;
            }

            return false;
        }

        private bool EsTodoLetras(string texto)
        {
            for (int i = 0; i < texto.Length; i++)
            {
                if (!char.IsLetter(texto[i]))
                    return false;
            }

            return true;
        }

        private string DescodificarFenomeno(string grupo)
        {
            string intensidad = "";

            if (grupo.StartsWith("-"))
            {
                intensidad = "Débil: ";
                grupo = grupo.Substring(1);
            }
            else if (grupo.StartsWith("+"))
            {
                intensidad = "Fuerte: ";
                grupo = grupo.Substring(1);
            }

            string proximidad = "";

            if (grupo.StartsWith("VC"))
            {
                proximidad = " en las proximidades: ";
                grupo = grupo.Substring(2);
            }

            string resultado = "";

            if (grupo.Contains("TS")) resultado += "tormenta";
            if (grupo.Contains("SH")) resultado += "chubascos";
            if (grupo.Contains("RA")) resultado += SepararTexto(resultado) + "lluvia";
            if (grupo.Contains("DZ")) resultado += SepararTexto(resultado) + "llovizna";
            if (grupo.Contains("SN")) resultado += SepararTexto(resultado) + "nieve";
            if (grupo.Contains("FG")) resultado += SepararTexto(resultado) + "niebla";
            if (grupo.Contains("BR")) resultado += SepararTexto(resultado) + "neblina";
            if (grupo.Contains("HZ")) resultado += SepararTexto(resultado) + "calima";
            if (grupo.Contains("FZ")) resultado += SepararTexto(resultado) + "engelante";
            if (grupo.Contains("GR")) resultado += SepararTexto(resultado) + "granizo";
            if (grupo.Contains("GS")) resultado += SepararTexto(resultado) + "granizo pequeño";
            if (grupo.Contains("SQ")) resultado += SepararTexto(resultado) + " turbonada";
            if (grupo.Contains("DS")) resultado += SepararTexto(resultado) + "tormenta de polvo";
            if (grupo.Contains("SS")) resultado += SepararTexto(resultado) + "tormenta de arena";

            if (resultado.Length == 0)
                resultado = grupo;

            return intensidad + resultado + proximidad;
        }

        private string SepararTexto(string texto)
        {
            if (texto.Length == 0)
                return "";

            return " y ";
        }

        private bool EsGrupoNubes(string grupo)
        {
            return grupo.StartsWith("FEW")
                || grupo.StartsWith("SCT")
                || grupo.StartsWith("BKN")
                || grupo.StartsWith("OVC")
                || grupo.StartsWith("VV");
        }

        private string DescodificarNubes(string grupo)
        {
            string cantidad = "";
            string alturaTexto = "";

            if (grupo.StartsWith("FEW"))
            {
                cantidad = "Pocas nubes";
                alturaTexto = grupo.Substring(3, 3);
            }
            else if (grupo.StartsWith("SCT"))
            {
                cantidad = "Nubes dispersas";
                alturaTexto = grupo.Substring(3, 3);
            }
            else if (grupo.StartsWith("BKN"))
            {
                cantidad = "Cielo muy nuboso";
                alturaTexto = grupo.Substring(3, 3);
            }
            else if (grupo.StartsWith("OVC"))
            {
                cantidad = "Cielo cubierto";
                alturaTexto = grupo.Substring(3, 3);
            }
            else
            {
                return "Visibilidad vertical " + grupo.Substring(2) + " cientos de pies.";
            }

            int altura;
            if (int.TryParse(alturaTexto, out altura))
                return cantidad + " a unos " + (altura * 100) + " pies.";

            return cantidad + ".";
        }

        private bool EsTemperatura(string grupo)
        {
            return grupo.Length == 5
                && grupo.Contains("/")
                && (char.IsDigit(grupo[0]) || grupo[0] == 'M');
        }

        private string DescodificarTemperatura(string grupo)
        {
            string[] valores = grupo.Split('/');
            string temp = ConvertirTemperatura(valores[0]);
            string rocio = ConvertirTemperatura(valores[1]);

            return "Temperatura: " + temp + " °C; punto de rocío: " + rocio + " °C.";
        }

        private string ConvertirTemperatura(string valor)
        {
            if (valor.StartsWith("M"))
                return "-" + valor.Substring(1);

            return valor;
        }

        private void METEO_Load(object sender, EventArgs e)
        {

        }
    }
}
