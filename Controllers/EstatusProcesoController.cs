using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PolyempaquesOT_API.Models;

namespace PolyempaquesOT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstatusProcesoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EstatusProcesoController(AppDbContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [EnableCors("AllowOrigin")]
        public IActionResult Get()
        {
            try
            {
                var ep = _context.EstatusProceso;
                return Ok(ep);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        [EnableCors("AllowOrigin")]
        public IActionResult Post([FromBody] EstatusProceso info)
        {
            try
            {
                _context.EstatusProceso.Add(info);
                _context.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut]
        [EnableCors("AllowOrigin")]
        public IActionResult Put([FromBody] EstatusProceso info)
        {
            try
            {
                _context.EstatusProceso.Update(info);
                _context.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{idEstatus}")]
        [EnableCors("AllowOrigin")]
        public IActionResult Delete(int idEstatus)
        {
            try
            {
                var ep = _context.EstatusProceso.FirstOrDefault(p => p.idEstatus == idEstatus);
                _context.EstatusProceso.Remove(ep);
                _context.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
