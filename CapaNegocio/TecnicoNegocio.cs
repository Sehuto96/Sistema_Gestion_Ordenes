using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;


namespace CapaNegocio
{
    public class TecnicoNegocio
    {
        TecnicoDatos _datos = new TecnicoDatos();

        public List<TecnicoEntidad> ObtenerTecnicos()
        {
            return _datos.ListarTecnicos();
        }

        public TecnicoEntidad ObtenerPorId(int tecnicoId)
        {
            return _datos.ObtenerPorId(tecnicoId);
        }

        public bool GuardarFirma(int tecnicoId, string firmaBase64)
        {
            return _datos.GuardarFirma(tecnicoId, firmaBase64);
        }
    }

}
