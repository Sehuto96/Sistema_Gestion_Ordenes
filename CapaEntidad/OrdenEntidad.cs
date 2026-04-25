using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class OrdenEntidad
    {
        public int OrdenId { get; set; }
        public int NumeroOrden { get; set; }
        public string Fecha { get; set; }
        public int ClienteId { get; set; }
        public string NombreCliente { get; set; }
        public string Celular { get; set; }
        public string Ciudad { get; set; }
        public int TecnicoId { get; set; }
        public string NombreTecnico { get; set; }
        public string DescripcionServicio { get; set; }
        public string TipoServicio { get; set; }
        public string Estado { get; set; }
        public bool GeneraFactura { get; set; }
        public bool GeneraGarantia { get; set; }
        public string Observaciones { get; set; }
        public string NIT { get; set; }
        public string Direccion { get; set; }
        public string Email { get; set; }
        public string TrabajoRealizado { get; set; }
        public string NombreRecibe { get; set; }
        public DateTime? FechaCierre { get; set; }
        public string TipoMaquina { get; set; }
        public string NumeroSerial { get; set; }
        public string MarcaMaquina { get; set; }
    }
}
