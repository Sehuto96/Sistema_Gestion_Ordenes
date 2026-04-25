using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class ConexionDB
    {
        private string cadenaConexion =
            "Server=SEBASTIAN_HT\\MSSQLSERVER01;Database=TecnicentroLosColores;User Id=sa;Password=Admin1234;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
