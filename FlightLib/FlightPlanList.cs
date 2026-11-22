using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class FlightPlanList 
    {
        
        List<FlightPlan> lista = new List<FlightPlan>();
        
        PositionStack StackPosiciones = new PositionStack();

        double tiempo = 0;
        double distanciaSeguridad = 0;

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


        // ==================================== CARGA DE ARCHIVOS ==================================== //

        /// <summary>
        /// Carga los planes de vuelo del archivo de texto en la lista.
        /// </summary>
        /// <param name="filename">Nombre del archivo a leer</param>
        public int CargarArchivo(string filename)
        {
            try
            {
                StreamReader file = new StreamReader(filename);
                string line = file.ReadLine();
                string[] trozos = line.Split('/');

                if (trozos.Length != 2)
                {
                    return -1;
                }

                else
                {
                    try
                    {
                        this.tiempo = Convert.ToDouble(trozos[0]);
                        this.distanciaSeguridad = Convert.ToDouble(trozos[1]);
                    }
                    catch (FormatException)
                    {
                        return -1;
                    }
                }

                line = file.ReadLine();
                FlightPlanList nuevaLista = new FlightPlanList();

                while (line != null)
                {
                    trozos = line.Split('/');

                    if (trozos.Length != 6)
                        return -1;

                    else
                    {
                        try
                        {
                            string identificador = trozos[0];
                            double pos0X = Convert.ToDouble(trozos[1]);
                            double pos0Y = Convert.ToDouble(trozos[2]);
                            double posFX = Convert.ToDouble(trozos[3]);
                            double posFY = Convert.ToDouble(trozos[4]);
                            double velocidad = Convert.ToDouble(trozos[5]);

                            FlightPlan plan = new FlightPlan(identificador, pos0X, pos0Y, posFX, posFY, velocidad);

                            
                            nuevaLista.AddFlightPlan(plan);
                        }

                        catch (FormatException)
                        {
                            return -1;
                        }
                    }

                    line = file.ReadLine();
                }

                file.Close();
                lista = nuevaLista.lista;
                
                return 0;
            }

            catch (FileNotFoundException)
            {
                return -2;
            }

        }

        /// <summary>
        /// Guarda en el archivo especificado los datos de los planes de vuelo en la lista
        /// </summary>
        /// <param name="filename">Nombre del archivo a escribir</param>
        /// <returns></returns>
        public int GuardarArchivo(string filename)
        {
            try
            {
                StreamWriter file = new StreamWriter(filename);
                file.WriteLine(tiempo + "/" + distanciaSeguridad);

                int i = 0;

                while (i < lista.Count)
                {
                    file.WriteLine(lista[i].GetId() + "/" + lista[i].GetActualPosition().GetX() + "/" + lista[i].GetActualPosition().GetY() +
                                                 "/" + lista[i].GetFinalPosition().GetX() + "/" + lista[i].GetFinalPosition().GetY() +
                                                 "/" + lista[i].GetVelocidad());
                    i++;

                }

                file.Close();
                return 0;
            }

            catch (FileNotFoundException)
            {
                return -1;
            }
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
