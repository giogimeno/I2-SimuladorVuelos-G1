using System;

namespace FlightLib
{
    public class FlightPlan
    {
        string id;
        string operador;
        Position initialPosition;
        Position currentPosition; 
        Position finalPosition; 
        double velocidad;

        bool guardada = false;

        // ==================================== CONSTRUCTORES ==================================== //
        public FlightPlan(string id, double cpx, double cpy, double fpx, double fpy, double velocidad)
        {
            this.id = id;
            this.operador = "Desconocido";
            this.initialPosition = new Position(cpx, cpy);
            this.currentPosition = new Position(cpx, cpy);
            this.finalPosition = new Position(fpx, fpy);
            this.velocidad = velocidad;
        }

        public FlightPlan(string id, string operador, double cpx, double cpy, double fpx, double fpy, double velocidad)
        {
            if (operador != null && operador != "") { this.operador = operador; }
            else { this.operador = "Desconocido"; }
            this.id = id;
            this.initialPosition = new Position(cpx, cpy);
            this.currentPosition = new Position(cpx, cpy);
            this.finalPosition = new Position(fpx, fpy);
            this.velocidad = velocidad;
        }

        // ==================================== SETS & GETS ==================================== //
        public Position GetActualPosition()
        { return this.currentPosition; }

        public void SetActualPosition(Position pos)
        { this.currentPosition = pos; }

        public Position GetFinalPosition()
        { return this.finalPosition; }

        public Position GetInitialPosition()
        { return this.initialPosition; }

        public string GetId()
        { return this.id; }

        public double GetVelocidad()
        { return this.velocidad; }

        public double GetVelocidadX()
        {
            double dX = this.finalPosition.GetX() - this.currentPosition.GetX();
            double dY = this.finalPosition.GetY() - this.currentPosition.GetY();
            double distanciaTotal = Math.Sqrt(dX * dX + dY * dY);

            if (distanciaTotal == 0)
            { return 0; }

            return (dX / distanciaTotal) * this.velocidad;
        }

        public double GetVelocidadY()
        {
            double dX = this.finalPosition.GetX() - this.currentPosition.GetX();
            double dY = this.finalPosition.GetY() - this.currentPosition.GetY();
            double distanciaTotal = Math.Sqrt(dX * dX + dY * dY);

            if (distanciaTotal == 0)
            {
                return 0;
            }

            return (dY / distanciaTotal) * this.velocidad;
        }

        public void SetVelocidad(double velocidad)
        { this.velocidad = velocidad; }

        public string GetOperador()
        { return this.operador; }

        public void SetOperador(string operador)
        { this.operador = operador; }

        // ==================================== MOVIMIENTO Y COLISIONES ==================================== //
        /// <summary>
        /// Mueve el vuelo a la posición correspondiente a viajar durante el tiempo que se recibe como parámetro
        /// </summary>
        /// <param name="tiempo"></param>
        public void Mover(double tiempo)
        {
            //Calculamos la distancia recorrida en el tiempo dado
            double distancia = tiempo * this.velocidad / 60;

            //Calculamos la distancia restante hasta posición final
            double dX = this.finalPosition.GetX() - this.currentPosition.GetX();
            double dY = this.finalPosition.GetY() - this.currentPosition.GetY();
            double distanciaRestante = Math.Sqrt(dX * dX + dY * dY);

            if (distanciaRestante == 0)
            {
                return; // Ya estamos en la posición final, no hacemos nada
            }
            if (distancia >= distanciaRestante)
            {
                //Si en este paso llegaría o se pasaría del final lo colocamos exactamente en el final 
                currentPosition = new Position(finalPosition.GetX(), finalPosition.GetY());
            }
            else
            {
                //Calculamos las razones trigonométricas
                double coseno = dX / distanciaRestante;
                double seno = dY / distanciaRestante;

                //Calculamos la nueva posición del vuelo
                double x = this.currentPosition.GetX() + coseno * distancia;
                double y = this.currentPosition.GetY() + seno * distancia;
                currentPosition = new Position(x, y);
            }
        }

        /// <summary>
        /// Indica si hay colisión con un vuelo por el mero hecho de no situarse a más de la distancia minima
        /// </summary>
        /// <param name="secundario"> Plan de vuelo al que se compara</param>
        /// <param name="distancia_minima"> Distancia mínima a partir de la cual se considera colisión</param>
        /// <returns></returns>
        public bool HayColisionConElVuelo(FlightPlan secundario, double distancia_minima)
        {
            if (this.Distancia(secundario) < distancia_minima)
            { return true; }
            else
            { return false; }
        }
        
        /// <summary>
        /// Escribe en consola los datos del plan de vuelo
        /// </summary>
        public void EscribeConsola()
        // escribe en consola los datos del plan de vuelo
        {
            Console.WriteLine("******************************");
            Console.WriteLine("Datos del vuelo: ");
            Console.WriteLine("Identificador: {0}", id);
            Console.WriteLine("Velocidad: {0}", velocidad);
            Console.WriteLine("Posición PosActual: ({0},{1})", currentPosition.GetX(), currentPosition.GetY());
            Console.WriteLine("******************************");
        }

        /// <summary>
        /// Devuelve la distancia a un segundo plan de vuelo, calculada a partir de la posición actual de ambos vuelos
        /// </summary>
        /// <param name="secundario"> Plan de vuelo al que se compara</param>
        /// <returns></returns>
        public double Distancia(FlightPlan secundario)
        {
            double distancia = this.GetActualPosition().Distancia(secundario.GetActualPosition());
            return distancia;
        }
        
        /// <summary>
        /// Resetea el plan de vuelo a su posicion inicial
        /// </summary>
        public void Restart()
        { this.currentPosition = this.initialPosition; }

        /// <summary>
        /// Devuelve la posición futura de un plan de vuelo después de un tiempo determinado en minutos, calculando la posición a partir de la velocidad y la dirección del vuelo.
        /// </summary>
        /// <param name="minutos"> Tiempo en minutos</param>
        /// <returns></returns>
        public Position GetPosicionFutura(double minutos)
        {
            Position PosActual = this.GetActualPosition();
            Position PosFinal = this.GetFinalPosition();
            double distanciaRestante = PosActual.Distancia(PosFinal);

            if (distanciaRestante == 0 || velocidad <= 0)
            {
                return new Position(PosFinal.GetX(), PosFinal.GetY());
            }

            double distanciaRecorrida = velocidad * minutos / 60;

            if (distanciaRecorrida >= distanciaRestante)
            {
                return new Position(PosFinal.GetX(), PosFinal.GetY());
            }

            double proporcion = distanciaRecorrida / distanciaRestante;

            double x = PosActual.GetX() + (PosFinal.GetX() - PosActual.GetX()) * proporcion;
            double y = PosActual.GetY() + (PosFinal.GetY() - PosActual.GetY()) * proporcion;

            return new Position(x, y);
        }

        /// <summary>
        /// Resuelve si hay conflicto entre dos vuelos, y en caso de que lo haya devuelve el tiempo hasta el punto de máxima aproximación y la distancia mínima alcanzada
        /// </summary>
        /// <param name="planB"> Plan de vuelo al que se compara</param>
        /// <param name="diametro"> Distancia mínima a partir de la cual se considera colisión</param>
        /// <returns></returns>
        public ResultadoPrediccionColisiones PredecirConflicto(FlightPlan planB, double diametro)
        {
            Position posA = this.GetActualPosition();
            Position posB = planB.GetActualPosition();

            double dX0 = posA.GetX() - posB.GetX();
            double dY0 = posA.GetY() - posB.GetY();

            double dVx = this.GetVelocidadX() - planB.GetVelocidadX();
            double dVy = this.GetVelocidadY() - planB.GetVelocidadY();

            double denominador = (dVx * dVx) + (dVy * dVy);
            double tMin = 0;

            // Si no van en paralelo, calculamos el tiempo de máxima aproximación
            if (Math.Abs(denominador) > 0.000001)
            {
                tMin = -((dX0 * dVx) + (dY0 * dVy)) / denominador;
                if (tMin < 0)
                {
                    tMin = 0; // Si el punto más cercano fue en el pasado, evaluamos la distancia PosActual (t = 0)
                }
            }

            // Posición relativa en tMin
            double dX_min = dX0 + dVx * tMin;
            double dY_min = dY0 + dVy * tMin;

            // Distancia euclídea real en el punto más cercano
            double distanciaRealMinima = Math.Sqrt((dX_min * dX_min) + (dY_min * dY_min));

            bool hayColision = distanciaRealMinima <= diametro;

            return new ResultadoPrediccionColisiones(tMin, distanciaRealMinima, hayColision);

        }
        public void SetPosicionFinalGuardada(bool guardada)
        {
            this.guardada = guardada;
        }
        public bool GetPosicionFinalGuardada()
        {
            return guardada;
        }
    }
}