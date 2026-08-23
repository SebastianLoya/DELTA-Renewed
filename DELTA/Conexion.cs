using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace DELTA
{
  
}

namespace Delta
    {
        internal class Conexion
        {
            private static string cadena = "Data Source=Delta.db;Version=3;";

            public static SQLiteConnection ObtenerConexion()
            {
                SQLiteConnection conexion = new SQLiteConnection(cadena);
                conexion.Open();
                return conexion;
            }


        }
    }

