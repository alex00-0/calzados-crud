using DtoModel.Calzado;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mvc.Bussnies.CalzadoB;

namespace Mvc.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class CalzadoController : ControllerBase
    {
        private readonly ICalzadoBussnies _bussnies;

        public CalzadoController(ICalzadoBussnies bussnies)
        {
            _bussnies = bussnies;
        }

        [HttpGet]
        public async Task<ActionResult<List<CalzadoDto>>> GetAll()
            => Ok(await _bussnies.GetAll());

        [HttpGet("{id}")]
        public async Task<ActionResult<CalzadoDto>> GetById(int id)
        {
            CalzadoDto? calzado = await _bussnies.GetById(id);
            if (calzado == null) return NotFound(new { message = "Calzado no encontrado" });
            return Ok(calzado);
        }

        [HttpPost]
        public async Task<ActionResult<CalzadoDto>> Create([FromBody] CalzadoDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            CalzadoDto result = await _bussnies.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut]
        public async Task<ActionResult<CalzadoDto>> Update([FromBody] CalzadoDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            CalzadoDto? result = await _bussnies.Update(request);
            if (result == null) return NotFound(new { message = "Calzado no encontrado" });
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            CalzadoDto? calzado = await _bussnies.GetById(id);
            if (calzado == null) return NotFound(new { message = "Calzado no encontrado" });
            await _bussnies.Delete(id);
            return NoContent();
        }
    }
}