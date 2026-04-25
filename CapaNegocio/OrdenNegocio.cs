using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class OrdenNegocio
    {
        OrdenDatos _datos = new OrdenDatos();

        public int ObtenerSiguienteNumero()
        {
            return _datos.ObtenerSiguienteNumero();
        }

        public List<OrdenEntidad> ObtenerOrdenes()
        {
            return _datos.ListarOrdenes();
        }

        public List<OrdenEntidad> ObtenerTodas()
        {
            return _datos.ListarOrdenes();
        }

        public List<OrdenEntidad> ObtenerPorTecnico(int tecnicoId)
        {
            return _datos.ListarOrdenesPorTecnico(tecnicoId);
        }

        public (bool ok, string mensaje) GuardarOrden(OrdenEntidad orden)
        {
            // Validación 1: descripción obligatoria
            if (string.IsNullOrWhiteSpace(orden.DescripcionServicio))
                return (false, "Debe escribir la descripción del servicio.");

            // Validación 2: debe tener cliente
            if (orden.ClienteId == 0)
                return (false, "Debe seleccionar o registrar un cliente.");

            // Validación 3: debe tener técnico
            if (orden.TecnicoId == 0)
                return (false, "Debe seleccionar un técnico.");

            // Validación 4: debe tener tipo de servicio
            if (string.IsNullOrWhiteSpace(orden.TipoServicio))
                return (false, "Debe seleccionar el tipo de servicio.");

            bool resultado = _datos.GuardarOrden(orden);

            return resultado
                ? (true, "Orden guardada correctamente.")
                : (false, "Ocurrió un error al guardar. Intente de nuevo.");
        }

        public OrdenEntidad ObtenerPorId(int ordenId)
        {
            return _datos.ObtenerPorId(ordenId);
        }

        public bool CambiarEstado(int ordenId, string nuevoEstado,
                string trabajoRealizado = null, string nombreRecibe = null,
                string tipoMaquina = null, string numeroSerial = null,
                string marcaMaquina = null)
        {
            return _datos.CambiarEstado(ordenId, nuevoEstado,
                trabajoRealizado, nombreRecibe,
                tipoMaquina, numeroSerial, marcaMaquina);
        }

        public (bool ok, string mensaje) EditarOrden(OrdenEntidad orden)
        {
            if (string.IsNullOrWhiteSpace(orden.DescripcionServicio))
                return (false, "La descripción del servicio es obligatoria.");

            if (orden.TecnicoId == 0)
                return (false, "Debe seleccionar un técnico.");

            if (string.IsNullOrWhiteSpace(orden.TipoServicio))
                return (false, "Debe seleccionar el tipo de servicio.");

            bool resultado = _datos.EditarOrden(orden);
            return resultado
                ? (true, "Orden actualizada correctamente.")
                : (false, "Error al actualizar. Intente de nuevo.");
        }
    }
}
