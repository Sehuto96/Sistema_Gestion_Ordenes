using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class ClienteDatos
    {
        ConexionDB conexion = new ConexionDB();

        // Busca clientes por nombre o celular (para el autocomplete)
        public List<ClienteEntidad> BuscarClientes(string termino)
        {
            List<ClienteEntidad> lista = new List<ClienteEntidad>();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    @"SELECT TOP 10 ClienteId, Nombre, Celular, 
                             Ciudad, NIT, EsClienteNuevo
                      FROM Clientes
                      WHERE Nombre LIKE @Termino 
                         OR Celular LIKE @Termino
                      ORDER BY Nombre", con);

                cmd.Parameters.AddWithValue("@Termino", "%" + termino + "%");

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new ClienteEntidad
                    {
                        ClienteId = (int)reader["ClienteId"],
                        Nombre = reader["Nombre"].ToString(),
                        Celular = reader["Celular"].ToString(),
                        Ciudad = reader["Ciudad"].ToString(),
                        NIT = reader["NIT"].ToString(),
                        EsClienteNuevo = (bool)reader["EsClienteNuevo"]
                    });
                }
            }
            return lista;
        }

        // Guarda un cliente nuevo
        public int GuardarCliente(ClienteEntidad cliente)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Clientes 
                        (Nombre, Email, Celular, TelefonoFijo, 
                         Ciudad, Direccion, NIT, EsClienteNuevo)
                      OUTPUT INSERTED.ClienteId
                      VALUES 
                        (@Nombre, @Email, @Celular, @TelFijo,
                         @Ciudad, @Direccion, @NIT, 1)", con);

                cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@Email", cliente.Email ?? "");
                cmd.Parameters.AddWithValue("@Celular", cliente.Celular ?? "");
                cmd.Parameters.AddWithValue("@TelFijo", cliente.TelefonoFijo ?? "");
                cmd.Parameters.AddWithValue("@Ciudad", cliente.Ciudad ?? "");
                cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion ?? "");
                cmd.Parameters.AddWithValue("@NIT", cliente.NIT ?? "");

                // Retorna el Id del cliente recién creado
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
