using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class PositionStack
    {
        Stack<Queue<Position>> stack = new Stack<Queue<Position>>();

        // ==================================== SETS, GETS y CLEAR ==================================== //
        /// <summary>
        /// Añade un nuevo objeto al stack de clase Queue de Position para guardarla.
        /// </summary>
        /// <param name="positions"></param>
        public void AñadirPosicionesNuevas(Queue<Position> positions)
        {
            stack.Push(positions);
        }

        /// <summary>
        /// Devuelve una cola de posiciones para recuperar las posiciones anteriores
        /// </summary>
        /// <returns></returns>
        public Queue<Position> RecuperarPosicionesAnteriores()
        {
            if (stack.Count > 0)
            { return stack.Pop(); }

            else return null;
        }

        /// <summary>
        /// La pila se resetea
        /// </summary>
        public void Clear()
        {
            stack.Clear();
        }
    }
}
