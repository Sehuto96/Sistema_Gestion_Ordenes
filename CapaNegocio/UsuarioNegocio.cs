using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class UsuarioNegocio
    {
        UsuarioDatos _datos = new UsuarioDatos();

        public (bool ok, string mensaje, UsuarioEntidad usuario)
            ValidarLogin(string usuario, string contrasena)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(usuario))
                return (false, "Debe escribir el usuario.", null);

            if (string.IsNullOrWhiteSpace(contrasena))
                return (false, "Debe escribir la contraseña.", null);

            UsuarioEntidad encontrado = _datos.ValidarUsuario(usuario, contrasena);

            if (encontrado == null)
                return (false, "Usuario o contraseña incorrectos.", null);

            return (true, "Bienvenido " + encontrado.Nombre, encontrado);
        }
    }
}
