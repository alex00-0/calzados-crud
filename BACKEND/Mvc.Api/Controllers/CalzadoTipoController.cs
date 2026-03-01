using DtoModel.Calzado;
using Microsoft.AspNetCore.Mvc;
using Mvc.Bussnies.CalzadoTipoB;

namespace Mvc.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalzadoTipoController : ControllerBase
    {
        private readonly ICalzadoTipoBussnies _bussnies;

        public CalzadoTipoController(ICalzadoTipoBussnies bussnies)
        {
            _bussnies = bussnies;
        }

        [HttpGet]
        public async Task<ActionResult<List<CalzadoTipoDto>>> Get()
            => Ok(await _bussnies.GetAll());
    }
}