using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class ClienteEntidad
    {
        public int ClienteId { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Celular { get; set; }
        public string TelefonoFijo { get; set; }
        public string Ciudad { get; set; }
        public string Direccion { get; set; }
        public string NIT { get; set; }
        public bool EsClienteNuevo { get; set; }
        public bool AutorizaTratamientoDatos { get; set; }
    }
}
