using DtoModel.Calzado;
using Mvc.Repository.CalzadoTipoRepo.Contratos;

namespace Mvc.Bussnies.CalzadoTipoB
{
    public class CalzadoTipoBussnies : ICalzadoTipoBussnies
    {
        private readonly ICalzadoTipoRepository _repo;

        public CalzadoTipoBussnies(ICalzadoTipoRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<CalzadoTipoDto>> GetAll()
            => await _repo.GetAll();
    }
}