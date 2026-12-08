using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PolyempaquesOT_API.Models;

namespace PolyempaquesOT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimientoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MovimientoController(AppDbContext context)
        {
            this._context = context;
        }

        public class OdTyP
        {
            public int idOrdenDeTrabajo { get; set; }
            public int idProducto { get; set; }
        }
        public class MovimientosDeProducto
        {
            public virtual Producto producto { get; set; }
            public class Detalle
            {
                public object movimientos { get; set; }
                public decimal pesoSurtido { get; set; }
            }
        }

        [HttpPost]
        [EnableCors("AllowOrigin")]
        [Route("[action]/{idOrdenDeTrabajo}")]
        public IActionResult MovtosPorOdTyProd(int idOrdenDeTrabajo)
        {
            try
            {
                var ordenDeTrabajo = _context.OrdenDeTrabajo.FirstOrDefault(odt => odt.idOrdenDeTrabajo == idOrdenDeTrabajo);
                var productos = (from m in _context.Movimiento
                                 join p in _context.Producto on m.idProducto equals p.idProducto
                                 where m.idOrdenDeTrabajo == idOrdenDeTrabajo
                                 select p).Distinct().ToList();
                List<MovimientosDeProducto> mdp = new List<MovimientosDeProducto>();

                foreach (var p in productos)
                {
                    var movimientos = (from m in _context.Movimiento
                                       join maq in _context.Maquina on m.idMaquina equals maq.idMaquina
                                       join o in _context.Operador on m.idOperador equals o.idOperador
                                       join t in _context.Turno on o.idTurno equals t.idTurno
                                       where m.idOrdenDeTrabajo == idOrdenDeTrabajo && p.idProducto == m.idProducto
                                       select new
                                       {
                                           m.idMovimiento,
                                           m.peso,
                                           m.folioExtrusion,
                                           nombreOperador = o.nombre,
                                           nombreTurno = t.nombre,
                                           maq.idMaquina,
                                           nombreMaquina = maq.nombre
                                       }).ToList();
                    
                    decimal pesoSurtido = 0;
                    MovimientosDeProducto.Detalle detalle = new MovimientosDeProducto.Detalle();
                    detalle.pesoSurtido = pesoSurtido;
                    detalle.movimientos = movimientos;
                    foreach (var m in movimientos)
                    {
                        pesoSurtido = pesoSurtido + m.peso;
                    }
                    mdp.Add(new MovimientosDeProducto { producto = p });
                }
                //var movimientos = (from m in _context.Movimiento
                //                   join maq in _context.Maquina on m.idMaquina equals maq.idMaquina
                //                   join o in _context.Operador on m.idOperador equals o.idOperador
                //                   join t in _context.Turno on o.idTurno equals t.idTurno
                //                   where m.idOrdenDeTrabajo == info.idOrdenDeTrabajo && m.idProducto == info.idProducto
                //                   select new
                //                   {
                //                       m.idMovimiento,
                //                       m.peso,
                //                       m.folioExtrusion,
                //                       nombreOperador = o.nombre,
                //                       nombreTurno = t.nombre,
                //                       maq.idMaquina,
                //                       nombreMaquina = maq.nombre
                //                   }).ToList();                
                return Ok(new
                {
                    ordenDeTrabajo,
                    mdp
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [EnableCors("AllowOrigin")]
        public IActionResult Post([FromBody] Movimiento mov)
        {
            var ordenDeTrabajo = _context.OrdenDeTrabajo.FirstOrDefault(odt => odt.idOrdenDeTrabajo == mov.idOrdenDeTrabajo);
            var detalleOdT = _context.DetalleOdT.FirstOrDefault(dOdt => dOdt.idOrdenDeTrabajo == mov.idOrdenDeTrabajo && dOdt.idProducto == mov.idProducto);
            decimal pesoSurtido = (from m in _context.Movimiento
                                   where m.idProducto == mov.idProducto && m.idOrdenDeTrabajo == mov.idOrdenDeTrabajo
                                   select m.peso).Sum();
            decimal nuevoPesoSurtido = pesoSurtido + mov.peso;
            if (detalleOdT.cantidad == nuevoPesoSurtido)
            {
                ordenDeTrabajo.idEstatus = 2;
                _context.OrdenDeTrabajo.Update(ordenDeTrabajo);
                _context.SaveChanges();
            }
            if (nuevoPesoSurtido > detalleOdT.cantidad)
            {
                ordenDeTrabajo.idEstatus = 4;
                _context.OrdenDeTrabajo.Update(ordenDeTrabajo);
                _context.SaveChanges();
            }
            if (nuevoPesoSurtido < detalleOdT.cantidad)
            {
                ordenDeTrabajo.idEstatus = 1;
                _context.OrdenDeTrabajo.Update(ordenDeTrabajo);
                _context.SaveChanges();
            }
            try
            {
                _context.Movimiento.Add(mov);
                _context.SaveChanges();
                return Ok(mov);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //[HttpPut("{idMovimiento}")]
        //[EnableCors("AllowOrigin")]
        //public IActionResult Put([FromBody] Movimiento mov, int idMovimiento)
        //{
        //    try
        //    {
        //        var movimiento = _context.Movimiento.FirstOrDefault(m => m.idMovimiento == idMovimiento);
        //        movimiento.idTurno = mov.idTurno;
        //        movimiento.folioExtrusion = mov.folioExtrusion;
        //        movimiento.idProducto = mov.idProducto;
        //        movimiento.idMaquina = mov.idMaquina;
        //        movimiento.idOrdenDeTrabajo = mov.idOrdenDeTrabajo;
        //        movimiento.idOperador = mov.idOperador;
        //        movimiento.peso = mov.peso;
        //        _context.Movimiento.Update(movimiento);
        //        _context.SaveChanges();
        //        return Ok(movimiento);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

        [HttpDelete("{idMovimiento}")]
        [EnableCors("AllowOrigin")]
        public IActionResult Delete(int idMovimiento)
        {
            try
            {
                var mov = _context.Movimiento.FirstOrDefault(m => m.idMovimiento == idMovimiento);
                _context.Movimiento.Remove(mov);
                _context.SaveChanges();
                return Ok(mov);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
