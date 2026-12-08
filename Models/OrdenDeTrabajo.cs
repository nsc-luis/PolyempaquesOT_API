using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolyempaquesOT_API.Models
{
    public class OrdenDeTrabajo
    {
        [Key]
        public int idOrdenDeTrabajo { get; set; }
        public string? nombre { get; set; }
        public int idCliente { get; set; }
        public DateTime? fechaOrden { get; set; }
        public DateTime? fechaCompromiso { get; set; }
        public int idEstatus { get; set; }
    }
}
