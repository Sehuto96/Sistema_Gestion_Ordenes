using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class TecnicoDatos
    {
        ConexionDB conexion = new ConexionDB();

        public List<TecnicoEntidad> ListarTecnicos()
        {
            List<TecnicoEntidad> lista = new List<TecnicoEntidad>();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT TecnicoId, Nombre FROM Tecnicos ORDER BY Nombre", con);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new TecnicoEntidad
                    {
                        TecnicoId = (int)reader["TecnicoId"],
                        Nombre = reader["Nombre"].ToString()
                    });
                }
            }
            return lista;
        }

        public TecnicoEntidad ObtenerPorId(int tecnicoId)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT TecnicoId, Nombre, Email, Telefono, FirmaBase64 FROM Tecnicos WHERE TecnicoId = @Id", con);
                cmd.Parameters.AddWithValue("@Id", tecnicoId);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new TecnicoEntidad
                    {
                        TecnicoId = (int)reader["TecnicoId"],
                        Nombre = reader["Nombre"].ToString(),
                        Email = reader["Email"].ToString(),
                        Telefono = reader["Telefono"].ToString(),
                        FirmaBase64 = reader["FirmaBase64"].ToString()
                    };
                }
                return null;
            }
        }

        public bool GuardarFirma(int tecnicoId, string firmaBase64)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Tecnicos SET FirmaBase64 = @Firma WHERE TecnicoId = @Id", con);
                cmd.Parameters.AddWithValue("@Firma", firmaBase64);
                cmd.Parameters.AddWithValue("@Id", tecnicoId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
