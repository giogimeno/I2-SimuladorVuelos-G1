using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Text.RegularExpressions;

namespace FlightLib
{
    public class FlightPlanList 
    {
        
        List<FlightPlan> lista = new List<FlightPlan>();
        
        PositionStack StackPosiciones = new PositionStack();

        double tiempo = 0;
        double distanciaSeguridad = 0;
        int pasos = 0;   // ciclos de simulación ya hechos (se guardan y se recuperan al reanudar)

        // ==================================== PLANES DE VUELO Y MOVIMIENTO ==================================== //

        /// <summary>
        /// Añade un plan de vuelo a la lista
        /// </summary>
        /// <param name="p">Plan de Vuelo a añadir</param>
        /// <returns></returns>
        public int AddFlightPlan(FlightPlan p)
        {
            lista.Add(p);
            return 0;
        }

        /// <summary>
        /// Devuelve un plan de vuelo en la posicion de la lista dada como parametro
        /// </summary>
        /// <param name="i">Indice</param>
        /// <returns></returns>
        public FlightPlan GetFlightPlan(int i)
        {
            if (i < 0 || i >= lista.Count)
            { return null; }
            else
            { return lista[i]; }
        }

        public int GetNum()
        { return this.lista.Count; }

        /// <summary>
        /// Retrocede todos los planes de vuelo a su posicion previa
        /// </summary>
        /// <returns></returns>
        public int Retroceder()
        {
            Queue<Position> posicionesRetrocedidas = StackPosiciones.RecuperarPosicionesAnteriores();
            if (posicionesRetrocedidas != null)
            {
                foreach (FlightPlan plan in lista) plan.SetActualPosition(posicionesRetrocedidas.Dequeue());
                return 0;
            }
            return -1;
        }

        public bool TodosParados()
        {
            foreach (FlightPlan plan in lista)
            {
                if (plan.GetActualPosition().Distancia(plan.GetFinalPosition()) != 0)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Avanza todos los planes de vuelo a su posicion siguiente con el tiempo dado como parametro.
        /// </summary>
        /// <param name="tiempo">Tiempo a avanzar</param>

        public void Mover(double tiempo)
        {
            Queue<Position> posicionesActuales = new Queue<Position>();

            foreach (FlightPlan plan in lista)
            {
                posicionesActuales.Enqueue(plan.GetActualPosition());

                plan.Mover(tiempo);
            }
            StackPosiciones.AñadirPosicionesNuevas(posicionesActuales);
        }

        /// <summary>
        /// Resetea todos los planes de vuelo a su posicion inicial
        /// </summary>
        public void Reset()
        {
            foreach (FlightPlan plan in lista) plan.Restart();
            StackPosiciones.Clear();
        }

        // ==================================== SETS Y GETS ==================================== //
        public void SetDistanciaSeguridad(double distancia)
        {
            this.distanciaSeguridad = distancia;
        }

        public double GetDistanciaSeguridad()
        {
            return distanciaSeguridad;
        }
        public void SetPasos(int pasos)
        {
            this.pasos = pasos;
        }

        public int GetPasos()
        {
            return pasos;
        }

        public void SetTiempo(double tiempo)
        {
            this.tiempo = tiempo;
        }

        public double GetTiempo()
        {
            return tiempo;
        }

        public void EscribeConsola() 
        {
            foreach (FlightPlan plan in lista)
            {
                plan.EscribeConsola();
            }
        }

        // Límites que se comprueban al leer un fichero (tamaño de la pantalla de simulación)
        public const double LimiteX = 1150;
        public const double LimiteY = 700;
        public const double VelocidadMaxima = 20000;
        const int MaxErroresMostrados = 10;

        List<string> erroresCarga = new List<string>();
        int totalErroresCarga = 0;

        /// <summary>
        /// Texto con los errores de la última carga (una línea por error). Vacío si todo fue bien.
        /// </summary>
        public string GetErroresCarga()
        { return string.Join("\n", erroresCarga); }

        // ==================================== CARGA DE ARCHIVOS ==================================== //

        /// <summary>
        /// Carga los planes de vuelo del archivo de texto en la lista.
        /// </summary>
        /// <param name="filename">Nombre del archivo a leer</param>
        public int CargarArchivo(string filename)
        {
            erroresCarga = new List<string>();
            totalErroresCarga = 0;

            string[] lineas;
            try
            { lineas = File.ReadAllLines(filename); }
            catch (FileNotFoundException)
            {
                erroresCarga.Add("No se encuentra el archivo.");
                return -2;
            }
            catch (DirectoryNotFoundException)
            {
                erroresCarga.Add("No se encuentra la carpeta del archivo.");
                return -2;
            }
            catch (IOException ex)
            {
                erroresCarga.Add("No se puede leer el archivo: " + ex.Message);
                return -1;
            }
            catch (UnauthorizedAccessException ex)
            {
                erroresCarga.Add("No se puede leer el archivo: " + ex.Message);
                return -1;
            }

            bool hayConfiguracion = false;
            bool esPartidaGuardada = false;      // la primera línea tiene 3 números: tiempo/distancia/ciclos
            int nuevosPasos = 0;
            double nuevoTiempo = 0;
            double nuevaDistancia = 0;
            List<FlightPlan> nuevos = new List<FlightPlan>();
            List<string> idsVistos = new List<string>();      // ids ya leidos (en mayúsculas)
            List<int> lineasIds = new List<int>();            // línea donde apareció cada uno

            for (int i = 0; i < lineas.Length; i++)
            {
                int n = i + 1;                       // número de línea tal y como la ve el usuario
                string linea = lineas[i].Trim();
                if (linea == "" || linea.StartsWith("#"))
                { continue; }

                string[] trozos = linea.Split('/');

                // Primera línea con contenido: tiempo/distancia
                if (!hayConfiguracion)
                {
                    hayConfiguracion = true;
                    if (trozos.Length != 2 && trozos.Length != 3)
                    {
                        AnotarError(n, "la primera línea debe ser \"tiempo/distancia\" (por ejemplo 10/100) o, en una partida guardada, \"tiempo/distancia/ciclos\".");
                        continue;
                    }

                    if (trozos.Length == 3)
                    {
                        esPartidaGuardada = true;
                        int p;
                        if (!int.TryParse(trozos[2].Trim(), out p) || p < 0)
                        { AnotarError(n, "los ciclos de simulación (\"" + trozos[2].Trim() + "\") deben ser un entero igual o mayor que 0."); }
                        else
                        { nuevosPasos = p; }
                    }

                    double t, d;
                    if (!LeerNumero(trozos[0], out t) || t <= 0)
                    { AnotarError(n, "el tiempo de ciclo (\"" + trozos[0].Trim() + "\") debe ser un número mayor que 0."); }
                    else
                    { nuevoTiempo = t; }

                    if (!LeerNumero(trozos[1], out d) || d <= 0)
                    { AnotarError(n, "la distancia de seguridad (\"" + trozos[1].Trim() + "\") debe ser un número mayor que 0."); }
                    else
                    { nuevaDistancia = d; }
                    continue;
                }

                // Resto de líneas: un vuelo

                if (!esPartidaGuardada && trozos.Length != 6 && trozos.Length != 7)
                {
                    AnotarError(n, "tiene " + trozos.Length + " campos y debe tener 6 o 7: id/x0/y0/xf/yf/velocidad[/operador].");
                    continue;
                }

                int erroresAntes = totalErroresCarga;

                string id = trozos[0].Trim();
                if (!IdValido(id))
                { AnotarError(n, "el identificador \"" + id + "\" no es válido (de 1 a 20 letras, números, '-' o '_')."); }
                else
                {
                    int posicion = idsVistos.IndexOf(id.ToUpper());   // -1 si todavía no estaba
                    if (posicion != -1)
                    { AnotarError(n, "el identificador \"" + id + "\" ya se usó en la línea " + lineasIds[posicion] + "."); }
                    else
                    {
                        idsVistos.Add(id.ToUpper());
                        lineasIds.Add(n);
                    }
                }

                double x0 = LeerCoordenada(trozos[1], "x inicial", LimiteX, n);
                double y0 = LeerCoordenada(trozos[2], "y inicial", LimiteY, n);
                double xf = LeerCoordenada(trozos[3], "x final", LimiteX, n);
                double yf = LeerCoordenada(trozos[4], "y final", LimiteY, n);

                double v;
                if (!LeerNumero(trozos[5], out v) || v <= 0 || v > VelocidadMaxima)
                { AnotarError(n, "la velocidad (\"" + trozos[5].Trim() + "\") debe ser un número mayor que 0 y como mucho " + VelocidadMaxima + "."); }

                double xa = x0;
                double ya = y0;
                string operador = "";
                if (esPartidaGuardada)
                {
                    xa = LeerCoordenada(trozos[6], "x actual", LimiteX, n);
                    ya = LeerCoordenada(trozos[7], "y actual", LimiteY, n);
                    if (trozos.Length == 9)
                    { operador = trozos[8].Trim(); }
                }
                else if (trozos.Length == 7)
                { operador = trozos[6].Trim(); }   // fichero normal: el operador es opcional

                if (operador.Length > 40)
                { AnotarError(n, "el nombre del operador es demasiado largo (máximo 40 caracteres)."); }

                if (totalErroresCarga == erroresAntes && x0 == xf && y0 == yf)
                { AnotarError(n, "la posición inicial y la final son la misma."); }

                if (totalErroresCarga == erroresAntes)
                {
                    FlightPlan plan = new FlightPlan(id, operador, x0, y0, xf, yf, v);
                    plan.SetActualPosition(new Position(xa, ya));   // en un fichero normal xa,ya = x0,y0
                    nuevos.Add(plan);
                }
            }

            if (!hayConfiguracion)
            { AnotarError(1, "el archivo está vacío."); }
            else if (nuevos.Count == 0 && totalErroresCarga == 0)
            { AnotarError(lineas.Length, "el archivo no contiene ningún vuelo."); }

            if (totalErroresCarga > MaxErroresMostrados)
            { erroresCarga.Add("... y " + (totalErroresCarga - MaxErroresMostrados) + " errores más."); }

            if (totalErroresCarga > 0)
            { return -1; }   // la lista actual no se ha tocado

            this.tiempo = nuevoTiempo;
            this.distanciaSeguridad = nuevaDistancia;
            this.lista = nuevos;
            this.pasos = nuevosPasos;
            this.StackPosiciones.Clear();   // el historial de "retroceder" era de los vuelos anteriores
            return 0;
        }

        private void AnotarError(int linea, string texto)
        {
            totalErroresCarga++;
            if (totalErroresCarga <= MaxErroresMostrados)
            { erroresCarga.Add("Línea " + linea + ": " + texto); }
        }

        private double LeerCoordenada(string texto, string nombre, double limite, int linea)
        {
            double valor;
            if (!LeerNumero(texto, out valor))
            {
                AnotarError(linea, "la coordenada " + nombre + " (\"" + texto.Trim() + "\") no es un número.");
                return 0;
            }
            if (valor < 0 || valor > limite)
            {
                AnotarError(linea, "la coordenada " + nombre + " (" + valor.ToString(CultureInfo.InvariantCulture) + ") está fuera de la pantalla (de 0 a " + limite + ").");
                return 0;
            }
            return valor;
        }

        // Un id es válido si tiene de 1 a 20 caracteres y todos son letras, números, '-' o '_'
        private static bool IdValido(string id)
        {
            if (id.Length < 1 || id.Length > 20)
            { return false; }

            for (int i = 0; i < id.Length; i++)
            {
                char c = id[i];
                bool esLetra = (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
                bool esNumero = c >= '0' && c <= '9';
                if (!esLetra && !esNumero && c != '-' && c != '_')
                { return false; }
            }
            return true;
        }

        // Número con punto o coma decimal; rechaza texto, vacíos, NaN e infinitos
        private static bool LeerNumero(string texto, out double valor)
        {
            valor = 0;
            texto = texto.Trim().Replace(',', '.');
            if (texto.Length == 0)
            { return false; }
            if (!double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out valor))
            { return false; }
            return !double.IsNaN(valor) && !double.IsInfinity(valor);
        }


        /// <summary>
        /// Guarda en el archivo el estado completo de la simulación para poder reanudarla más tarde:
        /// tiempo, distancia, ciclos hechos y, de cada vuelo, su posición inicial, final, velocidad,
        /// posición actual y operador. Los ciclos se dan antes con SetPasos.
        /// </summary>
        /// <param name="filename">Nombre del archivo a escribir</param>
        /// <returns>0 si va bien, -1 si no se ha podido escribir</returns>
        public int GuardarArchivo(string filename)
        {
            StreamWriter file = null;
            try
            {
                file = new StreamWriter(filename);
                // El tercer número (ciclos) es lo que distingue una partida guardada de unos planes normales
                file.WriteLine(Texto(tiempo) + "/" + Texto(distanciaSeguridad) + "/" + pasos);

                int i = 0;
                while (i < lista.Count)
                {
                    FlightPlan plan = lista[i];
                    file.WriteLine(plan.GetId().Replace('/', '-') +
                                   "/" + Texto(plan.GetInitialPosition().GetX()) + 
                                   "/" + Texto(plan.GetInitialPosition().GetY()) +
                                   "/" + Texto(plan.GetFinalPosition().GetX()) + 
                                   "/" + Texto(plan.GetFinalPosition().GetY()) +
                                   "/" + Texto(plan.GetVelocidad()) +
                                   "/" + Texto(plan.GetActualPosition().GetX()) + 
                                   "/" + Texto(plan.GetActualPosition().GetY()) +
                                   "/" + plan.GetOperador().Replace('/', '-'));
                    i++;
                }
                return 0;
            }
            catch (IOException)
            {
                return -1;
            }
            catch (UnauthorizedAccessException)
            {
                return -1;
            }
            finally
            {
                if (file != null)
                { file.Close(); }   // se cierra siempre, aunque haya fallado algo
            }
        }

        // Número con punto decimal y todos los decimales (para que al cargarlo salga exactamente el mismo)
        private static string Texto(double numero)
        {
            return numero.ToString("G17", CultureInfo.InvariantCulture);
        }

        // ==================================== GESTOR DE CONFLICTOS ==================================== //

        /// <summary>
        /// Cuenta cuántas parejas de vuelos están en conflicto (cada pareja se cuenta una sola vez).
        /// </summary>
        public int ContarConflictos()
        { double margenSeguridad = this.distanciaSeguridad / 2.0;
            int conflictos = 0;
            for (int i = 0; i < this.lista.Count; i++)
            {
                for (int j = i + 1; j < this.lista.Count; j++)
                {
                    ResultadoPrediccionColisiones res = this.lista[i].PredecirConflicto(this.lista[j], margenSeguridad);
                    if (res.HayColision)
                    { conflictos++; }
                }
            }
            return conflictos;
        }

        /// <summary>
        /// Devuelve una lista con las parejas de vuelos en conflicto, por ejemplo "A1 - A2".
        /// </summary>
        public List<string> ObtenerParejasEnConflicto()
        {
            double margenSeguridad = this.distanciaSeguridad / 2.0;
            List<string> parejas = new List<string>();
            for (int i = 0; i < this.lista.Count; i++)
            {
                for (int j = i + 1; j < this.lista.Count; j++)
                {
                    ResultadoPrediccionColisiones res = this.lista[i].PredecirConflicto(this.lista[j], margenSeguridad);
                    if (res.HayColision)
                    {
                        parejas.Add(this.lista[i].GetId() + "-" + this.lista[j].GetId());
                    }
                }
            }
            return parejas;
        }

        /// <summary>
        /// Devuelve si existe algun conflicto en la lista de planes de vuelo
        /// </summary>
        /// <returns></returns>
        public bool ExisteConflictoConCualquiera()
        {
            return this.ContarConflictos() > 0;
        }

        /// <summary>
        /// Devuelve si el plan de vuelo en el indice dado como parametro participa en un conflicto
        /// </summary>
        /// <param name="indice"></param>
        /// <returns></returns>
        private bool ParticipaEnConflicto(int indice)
        {
            double margenSeguridad = this.distanciaSeguridad / 2.0;

            for (int j = 0; j < this.lista.Count; j++)
            {
                if (j != indice)
                {
                    ResultadoPrediccionColisiones res = this.lista[indice].PredecirConflicto(this.lista[j], margenSeguridad);
                    if (res.HayColision)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Devuelve el número de conflictos que habría si se cambiara la velocidad del plan de vuelo en el índice dado como parámetro a la velocidad especificada.
        /// </summary>
        /// <param name="indice"></param>
        /// <param name="velocidad"></param>
        /// <returns></returns>
        private int ContarConflictosConVelocidad(int indice, double velocidad)
        {
            double velocidadActual = this.lista[indice].GetVelocidad();

            this.lista[indice].SetVelocidad(velocidad);
            int conflictos = this.ContarConflictos();
            this.lista[indice].SetVelocidad(velocidadActual);

            return conflictos;
        }

        /// <summary>
        /// Aplica el mejor cambio, entrando velocidades originales y los conflictos que hay actualmente.
        /// </summary>
        /// <param name="velocidadesOriginales"></param>
        /// <param name="conflictosActuales"></param>
        /// <returns></returns>
        private bool AplicarMejorCambio(List<double> velocidadesOriginales, int conflictosActuales)
        {
            int mejorAvion = -1;
            double mejorVelocidad = 0;
            int mejorConflictos = conflictosActuales;

            for (int i = 0; i < this.lista.Count; i++)
            {
                // Solo probamos con los vuelos que están en conflicto
                if (this.ParticipaEnConflicto(i))
                {
                    // Probamos cambios cada vez mayores: 0,5%, 1%, 1,5% ... 50%
                    for (int paso = 1; paso <= 100; paso++)
                    {
                        double cambio = paso * 0.005;

                        double velocidadMenor = velocidadesOriginales[i] * (1 - cambio);
                        double velocidadMayor = velocidadesOriginales[i] * (1 + cambio);

                        int conflictosMenor = this.ContarConflictosConVelocidad(i, velocidadMenor);
                        int conflictosMayor = this.ContarConflictosConVelocidad(i, velocidadMayor);

                        // Solo guardamos la solución si mejora estrictamente,
                        // así nos quedamos con el cambio más pequeño posible
                        if (conflictosMenor < mejorConflictos)
                        {
                            mejorConflictos = conflictosMenor;
                            mejorAvion = i;
                            mejorVelocidad = velocidadMenor;
                        }
                        if (conflictosMayor < mejorConflictos)
                        {
                            mejorConflictos = conflictosMayor;
                            mejorAvion = i;
                            mejorVelocidad = velocidadMayor;
                        }
                    }
                }
            }

            if (mejorAvion == -1)
            {
                return false; // ningún cambio mejora la situación
            }

            this.lista[mejorAvion].SetVelocidad(mejorVelocidad);
            return true;
        }

        /// <summary>
        /// Intenta resolver los conflictos mediante cambios en velocidades de 50% a 150%.
        /// </summary>
        /// <returns></returns>
        public int IntentarResolverConflictos()
        {
            // Guardamos las velocidades originales para no salirnos nunca del margen 50% - 150%
            List<double> velocidadesOriginales = new List<double>();
            foreach (FlightPlan plan in this.lista)
            {
                velocidadesOriginales.Add(plan.GetVelocidad());
            }

            // Lista de factores a probar, ordenados de menor a mayor cambio:
            List<double> factores = new List<double>();
            for (int paso = 1; paso <= 100; paso++)
            {
                factores.Add(1 - paso * 0.005);
                factores.Add(1 + paso * 0.005);
            }

            // Mientras queden conflictos y todavía podamos mejorar, buscamos el mejor cambio
            int conflictosActuales = this.ContarConflictos();
            bool mejora = true;

            while (conflictosActuales > 0 && mejora)
            {
                mejora = false;
                int mejorAvion = -1;          // posición del vuelo que mejor resuelve
                double mejorVelocidad = 0;    // velocidad que hay que ponerle
                int mejorConflictos = conflictosActuales;

                for (int i = 0; i < this.lista.Count; i++)
                {
                    // Solo probamos con los vuelos que están en conflicto
                    if (this.ParticipaEnConflicto(i))
                    {
                        double velocidadActual = this.lista[i].GetVelocidad();

                        foreach (double factor in factores)
                        {
                            double pruebaVelocidad = velocidadesOriginales[i] * factor;
                            this.lista[i].SetVelocidad(pruebaVelocidad);

                            int conflictos = this.ContarConflictos();
                            if (conflictos < mejorConflictos)
                            {
                                mejorConflictos = conflictos;
                                mejorAvion = i;
                                mejorVelocidad = pruebaVelocidad;
                            }
                        }

                        // Dejamos el vuelo como estaba antes de las pruebas
                        this.lista[i].SetVelocidad(velocidadActual);
                    }
                }

                // Si hemos encontrado un cambio que mejora, lo aplicamos y volvemos a empezar
                if (mejorAvion != -1)
                {
                    this.lista[mejorAvion].SetVelocidad(mejorVelocidad);
                    conflictosActuales = mejorConflictos;
                    mejora = true;
                }
            }

            return conflictosActuales;
        }
    }
}
