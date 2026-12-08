using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace PolyempaquesOT_API.Models
{
    public class DetalleOdT
    {
        [Key]
        public int idDetalleOdT { get; set; }
        public int idOrdenDeTrabajo { get; set; }
        public int idProducto { get; set; }
        [Precision(10, 2)]
        public decimal cantidad { get; set; }
    }
}
