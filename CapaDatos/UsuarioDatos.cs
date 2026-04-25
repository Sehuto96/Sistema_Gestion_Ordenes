using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class UsuarioDatos
    {
        ConexionDB conexion = new ConexionDB();

        // Encripta la contraseña con MD5
        private string EncriptarMD5(string texto)
        {
            MD5 md5 = MD5.Create();
            byte[] inputBytes = Encoding.ASCII.GetBytes(texto);
            byte[] hashBytes = md5.ComputeHash(inputBytes);
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hashBytes.Length; i++)
                sb.Append(hashBytes[i].ToString("X2"));
            return sb.ToString();
        }

        // Valida usuario y contraseña
        public UsuarioEntidad ValidarUsuario(string usuario, string contrasena)
        {
            UsuarioEntidad usuarioEncontrado = null;
            string contrasenaEncriptada = EncriptarMD5(contrasena);

            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    @"SELECT UsuarioId, Nombre, Email, Usuario, Rol, 
                             ISNULL(TecnicoId, 0) AS TecnicoId
                      FROM Usuarios
                      WHERE Usuario = @Usuario 
                        AND Contrasena = @Contrasena
                        AND Activo = 1", con);

                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@Contrasena", contrasenaEncriptada);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    usuarioEncontrado = new UsuarioEntidad
                    {
                        UsuarioId = (int)reader["UsuarioId"],
                        Nombre = reader["Nombre"].ToString(),
                        Email = reader["Email"].ToString(),
                        Usuario = reader["Usuario"].ToString(),
                        Rol = reader["Rol"].ToString(),
                        TecnicoId = (int)reader["TecnicoId"]
                    };
                }
            }
            return usuarioEncontrado;
        }
    }
}
