using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class ClienteNegocio
    {
        ClienteDatos _datos = new ClienteDatos();

        public List<ClienteEntidad> BuscarClientes(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
                return new List<ClienteEntidad>();

            return _datos.BuscarClientes(termino);
        }

        public (bool ok, string mensaje, int clienteId) GuardarCliente(ClienteEntidad cliente)
        {
            // Validación: nombre obligatorio
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
                return (false, "El nombre del cliente es obligatorio.", 0);

            // Validación: celular obligatorio
            if (string.IsNullOrWhiteSpace(cliente.Celular))
                return (false, "El celular del cliente es obligatorio.", 0);

            int nuevoId = _datos.GuardarCliente(cliente);

            return nuevoId > 0
                ? (true, "Cliente guardado correctamente.", nuevoId)
                : (false, "Error al guardar el cliente.", 0);
        }
    }
}
