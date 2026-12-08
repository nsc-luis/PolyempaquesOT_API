using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PolyempaquesOT_API.Models;
using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace PolyempaquesOT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdenDeTrabajoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public OrdenDeTrabajoController(AppDbContext context)
        {
            this._context = context;
        }
        public class ArrProductos
        {
            public int idProducto { get; set; }
            public float cantidad { get; set; }
        }
        public class OdTyProducto
        {
            public virtual OrdenDeTrabajo odt { get; set; }
            public virtual DetalleOdT dOdT { get; set; }
        }

        [HttpGet]
        [EnableCors("AllowOrigin")]
        public IActionResult Get()
        {
            try
            {
                var odt = (from o in _context.OrdenDeTrabajo
                           join c in _context.Cliente on o.idCliente equals c.idCliente
                           join e in _context.EstatusProceso on o.idEstatus equals e.idEstatus
                           select new
                           {
                               o.idOrdenDeTrabajo,
                               o.nombre,
                               o.fechaOrden,
                               o.fechaCompromiso,
                               c.idCliente,
                               nombreCliente = c.nombre,
                               c.observacion,
                               e.idEstatus,
                               colorEstatus = e.color,
                               nombreEstatus = e.nombre
                           }).ToList();
                return Ok(odt);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("[action]/{idOrdenDeTrabajo}")]
        [EnableCors("AllowOrigin")]
        public IActionResult DetalleOdT(int idOrdenDeTrabajo)
        {
            try
            {
                var productosOdT = (from dodt in _context.DetalleOdT
                                    where dodt.idOrdenDeTrabajo == idOrdenDeTrabajo
                                    select dodt).ToList();
                return Ok(productosOdT);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [EnableCors("AllowOrigin")]
        public IActionResult Post([FromBody] OdTyProducto odtp)
        {
            try
            {
                OrdenDeTrabajo ordenDeTrabajo = new OrdenDeTrabajo();
                ordenDeTrabajo = odtp.odt;
                _context.OrdenDeTrabajo.Add(ordenDeTrabajo);
                _context.SaveChanges();

                DetalleOdT detalleOdT = new DetalleOdT();
                detalleOdT = odtp.dOdT;
                detalleOdT.idOrdenDeTrabajo = ordenDeTrabajo.idOrdenDeTrabajo;
                _context.DetalleOdT.Add(detalleOdT);
                _context.SaveChanges();

                return Ok(odtp);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [EnableCors("AllowOrigin")]
        public IActionResult Put([FromBody] OrdenDeTrabajo odt)
        {
            try
            {
                _context.OrdenDeTrabajo.Update(odt);
                _context.SaveChanges();
                return Ok(odt);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{idOrdenDeTrabajo}")]
        [EnableCors("AllowOrigin")]
        public IActionResult Delete(int idOrdenDeTrabajo)
        {
            try
            {
                var odt = _context.OrdenDeTrabajo.FirstOrDefault(o => o.idOrdenDeTrabajo == idOrdenDeTrabajo);
                _context.OrdenDeTrabajo.Remove(odt);
                _context.SaveChanges();
                return Ok(odt);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
