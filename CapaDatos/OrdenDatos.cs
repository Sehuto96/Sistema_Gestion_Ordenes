using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CapaDatos
{   
    public class OrdenDatos
    {
        ConexionDB conexion = new ConexionDB();

        // Obtiene el siguiente número de orden automáticamente
        public int ObtenerSiguienteNumero()
        {
            int numero = 1;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(MAX(NumeroOrden), 0) + 1 FROM Ordenes", con);
                numero = (int)cmd.ExecuteScalar();
            }
            return numero;
        }

        // Lista todas las órdenes
        public List<OrdenEntidad> ListarOrdenes()
        {
            List<OrdenEntidad> lista = new List<OrdenEntidad>();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    @"SELECT o.OrdenId, o.NumeroOrden, 
                             CONVERT(VARCHAR, o.Fecha, 103) AS Fecha,
                             c.Nombre AS NombreCliente, c.Celular, c.Ciudad,
                             t.Nombre AS NombreTecnico,
                             o.DescripcionServicio, o.TipoServicio, 
                             o.Estado, o.GeneraFactura, o.Observaciones
                      FROM Ordenes o
                      INNER JOIN Clientes c ON o.ClienteId = c.ClienteId
                      INNER JOIN Tecnicos t ON o.TecnicoId = t.TecnicoId
                      ORDER BY o.NumeroOrden DESC", con);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new OrdenEntidad
                    {
                        OrdenId = (int)reader["OrdenId"],
                        NumeroOrden = (int)reader["NumeroOrden"],
                        Fecha = reader["Fecha"].ToString(),
                        NombreCliente = reader["NombreCliente"].ToString(),
                        Celular = reader["Celular"].ToString(),
                        Ciudad = reader["Ciudad"].ToString(),
                        NombreTecnico = reader["NombreTecnico"].ToString(),
                        DescripcionServicio = reader["DescripcionServicio"].ToString(),
                        TipoServicio = reader["TipoServicio"].ToString(),
                        Estado = reader["Estado"].ToString(),
                        GeneraFactura = (bool)reader["GeneraFactura"],
                        Observaciones = reader["Observaciones"].ToString()
                    });
                }
            }
            return lista;
        }

        // Guarda una orden nueva
        public bool GuardarOrden(OrdenEntidad orden)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Ordenes 
                        (NumeroOrden, Fecha, ClienteId, TecnicoId, 
                         TipoServicio, DescripcionServicio, 
                         GeneraFactura, GeneraGarantia, Observaciones, Estado)
                      VALUES 
                        (@Numero, GETDATE(), @ClienteId, @TecnicoId,
                         @TipoServicio, @Descripcion,
                         @Factura, @Garantia, @Observaciones, 'Abierta')", con);

                cmd.Parameters.AddWithValue("@Numero", orden.NumeroOrden);
                cmd.Parameters.AddWithValue("@ClienteId", orden.ClienteId);
                cmd.Parameters.AddWithValue("@TecnicoId", orden.TecnicoId);
                cmd.Parameters.AddWithValue("@TipoServicio", orden.TipoServicio);
                cmd.Parameters.AddWithValue("@Descripcion", orden.DescripcionServicio);
                cmd.Parameters.AddWithValue("@Factura", orden.GeneraFactura);
                cmd.Parameters.AddWithValue("@Garantia", orden.GeneraGarantia);
                cmd.Parameters.AddWithValue("@Observaciones", orden.Observaciones ?? "");

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Lista órdenes solo de un técnico específico
        public List<OrdenEntidad> ListarOrdenesPorTecnico(int tecnicoId)
        {
            List<OrdenEntidad> lista = new List<OrdenEntidad>();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    @"SELECT o.OrdenId, o.NumeroOrden, 
                     CONVERT(VARCHAR, o.Fecha, 103) AS Fecha,
                     c.Nombre AS NombreCliente, c.Celular, c.Ciudad,
                     t.Nombre AS NombreTecnico,
                     o.DescripcionServicio, o.TipoServicio, 
                     o.Estado, o.GeneraFactura, o.Observaciones
              FROM Ordenes o
              INNER JOIN Clientes c ON o.ClienteId = c.ClienteId
              INNER JOIN Tecnicos t ON o.TecnicoId = t.TecnicoId
              WHERE o.TecnicoId = @TecnicoId
              ORDER BY o.NumeroOrden DESC", con);

                cmd.Parameters.AddWithValue("@TecnicoId", tecnicoId);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new OrdenEntidad
                    {
                        OrdenId = (int)reader["OrdenId"],
                        NumeroOrden = (int)reader["NumeroOrden"],
                        Fecha = reader["Fecha"].ToString(),
                        NombreCliente = reader["NombreCliente"].ToString(),
                        Celular = reader["Celular"].ToString(),
                        Ciudad = reader["Ciudad"].ToString(),
                        NombreTecnico = reader["NombreTecnico"].ToString(),
                        DescripcionServicio = reader["DescripcionServicio"].ToString(),
                        TipoServicio = reader["TipoServicio"].ToString(),
                        Estado = reader["Estado"].ToString(),
                        GeneraFactura = (bool)reader["GeneraFactura"],
                        Observaciones = reader["Observaciones"].ToString()
                    });
                }
            }
            return lista;
        }

        public OrdenEntidad ObtenerPorId(int ordenId)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    @"SELECT o.OrdenId, o.NumeroOrden,
             CONVERT(VARCHAR, o.Fecha, 103) AS Fecha,
             c.Nombre AS NombreCliente, c.Celular, c.Ciudad,
             c.NIT, c.Direccion, c.Email,
             t.Nombre AS NombreTecnico, o.TecnicoId,
             o.DescripcionServicio, o.TipoServicio,
             o.Estado, o.GeneraFactura, o.GeneraGarantia,
             o.Observaciones, o.TrabajoRealizado,
             o.NombreRecibe, o.FechaCierre,
             o.TipoMaquina, o.NumeroSerial, o.MarcaMaquina
      FROM Ordenes o
      INNER JOIN Clientes c ON o.ClienteId = c.ClienteId
      INNER JOIN Tecnicos t ON o.TecnicoId = t.TecnicoId
      WHERE o.OrdenId = @OrdenId", con);

                cmd.Parameters.AddWithValue("@OrdenId", ordenId);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new OrdenEntidad
                    {
                        OrdenId = (int)reader["OrdenId"],
                        NumeroOrden = (int)reader["NumeroOrden"],
                        Fecha = reader["Fecha"].ToString(),
                        NombreCliente = reader["NombreCliente"].ToString(),
                        Celular = reader["Celular"].ToString(),
                        Ciudad = reader["Ciudad"].ToString(),
                        NIT = reader["NIT"].ToString(),
                        Direccion = reader["Direccion"].ToString(),
                        Email = reader["Email"].ToString(),
                        NombreTecnico = reader["NombreTecnico"].ToString(),
                        TecnicoId = (int)reader["TecnicoId"],
                        DescripcionServicio = reader["DescripcionServicio"].ToString(),
                        TipoServicio = reader["TipoServicio"].ToString(),
                        Estado = reader["Estado"].ToString(),
                        GeneraFactura = (bool)reader["GeneraFactura"],
                        GeneraGarantia = (bool)reader["GeneraGarantia"],
                        Observaciones = reader["Observaciones"].ToString(),
                        TrabajoRealizado = reader["TrabajoRealizado"].ToString(),
                        NombreRecibe = reader["NombreRecibe"].ToString(),
                        FechaCierre = reader["FechaCierre"] as DateTime?,
                        TipoMaquina = reader["TipoMaquina"].ToString(),
                        NumeroSerial = reader["NumeroSerial"].ToString(),
                        MarcaMaquina = reader["MarcaMaquina"].ToString()
                    };
                }
                return null;
            }
        }

        public bool CambiarEstado(int ordenId, string nuevoEstado,
            string trabajoRealizado = null, string nombreRecibe = null,
            string tipoMaquina = null, string numeroSerial = null,
            string marcaMaquina = null)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                string sql = nuevoEstado == "Cerrada"
                    ? @"UPDATE Ordenes SET Estado = @Estado,
                    TrabajoRealizado = @Trabajo,
                    NombreRecibe     = @NombreRecibe,
                    TipoMaquina      = @TipoMaquina,
                    NumeroSerial     = @NumeroSerial,
                    MarcaMaquina     = @MarcaMaquina,
                    FechaCierre      = GETDATE()
                WHERE OrdenId = @OrdenId"
    :           "UPDATE Ordenes SET Estado = @Estado WHERE OrdenId = @OrdenId";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
                cmd.Parameters.AddWithValue("@OrdenId", ordenId);

                if (nuevoEstado == "Cerrada")
                {
                    cmd.Parameters.AddWithValue("@Trabajo", trabajoRealizado ?? "");
                    cmd.Parameters.AddWithValue("@NombreRecibe", nombreRecibe ?? "");
                    cmd.Parameters.AddWithValue("@TipoMaquina", tipoMaquina ?? "");
                    cmd.Parameters.AddWithValue("@NumeroSerial", numeroSerial ?? "");
                    cmd.Parameters.AddWithValue("@MarcaMaquina", marcaMaquina ?? "");
                }

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EditarOrden(OrdenEntidad orden)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    @"UPDATE Ordenes SET
                TecnicoId          = @TecnicoId,
                TipoServicio       = @TipoServicio,
                DescripcionServicio= @Descripcion,
                GeneraFactura      = @Factura,
                GeneraGarantia     = @Garantia,
                Observaciones      = @Observaciones
              WHERE OrdenId = @OrdenId", con);

                cmd.Parameters.AddWithValue("@TecnicoId", orden.TecnicoId);
                cmd.Parameters.AddWithValue("@TipoServicio", orden.TipoServicio);
                cmd.Parameters.AddWithValue("@Descripcion", orden.DescripcionServicio);
                cmd.Parameters.AddWithValue("@Factura", orden.GeneraFactura);
                cmd.Parameters.AddWithValue("@Garantia", orden.GeneraGarantia);
                cmd.Parameters.AddWithValue("@Observaciones", orden.Observaciones ?? "");
                cmd.Parameters.AddWithValue("@OrdenId", orden.OrdenId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
