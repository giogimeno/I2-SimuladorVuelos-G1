using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class Gestion
    {
        private SQLiteConnection conexion;
        
        /// <summary>
        /// Inicia la base de datos
        /// </summary>
        public void Iniciar()
        {
            string dataSource = "Data Source=registroProyecto";
            conexion = new SQLiteConnection(dataSource);
            conexion.Open();

            // Para crear la tabla de compañías de vuelo si no existe

            string sql = "CREATE TABLE IF NOT EXISTS companias (nombre TEXT PRIMARY KEY, telefono TEXT, email TEXT)";
            SQLiteCommand command = new SQLiteCommand(sql, conexion);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Cierra la base de datos
        /// </summary>
        public void Cerrar()
        {
            conexion.Close();
        }

        /// <summary>
        /// Devuelve el resultado de si una cuenta ya existe para autenticarla.
        /// </summary>
        /// <param name="usuario"></param>
        /// <param name="contraseña"></param>
        /// <returns></returns>
        public int EncontrarCuenta(string usuario, string contraseña)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM usuarios WHERE username = '" + usuario + "' AND password = '" + contraseña + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, conexion);
            adp.Fill(dt);
            int resultado = dt.Rows.Count;

            if (resultado == 1)
            {
                return 0;  //El usuario y contraseña ya existen
            }

            else
            {
                return -1;  //No existe esta cuenta              
            }
        }

        /// <summary>
        /// Encuentra un usuario por su nombre de usuario, y ve si el nombre de usuario ya está cogido
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public int EncontrarUsername(string username)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM usuarios WHERE username = '" + username + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, conexion);
            adp.Fill(dt);
            int resultado = dt.Rows.Count;

            if (resultado == 1)
            {
                return 0; //El usuario ya existe
            }

            else
            {
                return -1; //El usuario no se ha encontrado
            }
        }

        /// <summary>
        /// Añade un usuario a la base de datos
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public int AddUsuario(string username, string password)
        {
            int resultado = EncontrarCuenta(username, password);
            if (resultado == 0)
            {
                return -1;  //Significa que la cuenta ya está registrada
            }

            int resultado2 = EncontrarUsername(username);

            if (resultado2 == 0)
            {
                return -2;  //Significa que que ya hay un usario registrado con ese nombre de usuario
            }

            //si es cualquier otro resultado, se añade el usuario al registrarse

            else
            {
                string sql = "INSERT INTO usuarios VALUES ( '" + username + "', '" + password + "')";
                SQLiteCommand command = new SQLiteCommand(sql, conexion);
                int i = command.ExecuteNonQuery();

                if (i == 1)
                {
                    return 0;  //Añadido correctamente 
                }

                else
                {
                    return -1;  //No se ha podido añadir el usuario
                }
            }

        }

        // Ahora vienen los métodos de la clase de Compáñía

        public int BuscarCompania(string nombre)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companias WHERE nombre = '" + nombre + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, conexion);
            adp.Fill(dt);

            if (dt.Rows.Count == 1)
            {
                return 1;  // La compañía ya existe
            }
            else
            {
                return 0;  // No existe esa compañía
            }
        }

        public int AddCompañia(string nombre, string telefono, string email)
        {
            int resultado = BuscarCompania(nombre);
            if (resultado == 1)
            {
                return -1;  // No se añade la compañía porque ya existe
            }
            else
            {
                string sql = "INSERT INTO companias VALUES ('" + nombre + "', '" + telefono + "', '" + email + "')";
                SQLiteCommand command = new SQLiteCommand(sql, conexion);
                int res = command.ExecuteNonQuery();

                if (res == 1)
                {
                    return 0;  // Compañía añadida correctamente
                }

                else
                {
                    return -2;  // Error al añadir la compañía
                }
            }
        }

        public int BorrarCompañia(string nombre)
        {
            string sql = "DELETE FROM companias WHERE nombre = '" + nombre + "'";
            SQLiteCommand command = new SQLiteCommand(sql, conexion);
            int res = command.ExecuteNonQuery();

            if (res == 1)
            {
                return 0;   // Borrada correctamente
            }
            else
            {
                return -1;  // No se ha borrado porque no exstía esa compañía
            }

        }

        // Método para obtener introducir todas las compañías en una lista

        public List<Compañia> GetCompañias()
        {
            List<Compañia> lista = new List<Compañia>();

            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companias";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, conexion);
            adp.Fill(dt);

            int i = 0;
            while (i < dt.Rows.Count)
            {
                string nombre = Convert.ToString(dt.Rows[i]["nombre"]);
                string tel = Convert.ToString(dt.Rows[i]["telefono"]);
                string mail = Convert.ToString(dt.Rows[i]["email"]);
                lista.Add(new Compañia(nombre, tel, mail));
                i++;
            }

            return lista;
        }

        // te devueleve los datos de la compañía introducida
        public Compañia DameCompania(string nombre)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companias WHERE nombre = '" + nombre + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, conexion);
            adp.Fill(dt);

            if (dt.Rows.Count == 1)
            {
                string tel = Convert.ToString(dt.Rows[0]["telefono"]);
                string mail = Convert.ToString(dt.Rows[0]["email"]);
                return new Compañia(nombre, tel, mail);
            }
            else
            {
                return null;  // No existe esa compañía
            }
        }
    }
    
}
