using DtoModel.Calzado;
using Mvc.Repository.CalzadoRepo.Contratos;

namespace Mvc.Bussnies.CalzadoB
{
    public class CalzadoBussnies : ICalzadoBussnies
    {
        private readonly ICalzadoRepository _repo;

        public CalzadoBussnies(ICalzadoRepository repo)
        {
            _repo = repo;
        }

        public async Task<CalzadoDto> Create(CalzadoDto request)
            => await _repo.Create(request);

        public async Task Delete(int id)
            => await _repo.Delete(id);

        public async Task<List<CalzadoDto>> GetAll()
            => await _repo.GetAll();

        public async Task<CalzadoDto?> GetById(int id)
            => await _repo.GetById(id);

        public async Task<CalzadoDto?> Update(CalzadoDto request)
        {
            CalzadoDto? existe = await _repo.GetById(request.Id);
            if (existe == null) throw new Exception("Calzado a actualizar no existe");
            return await _repo.Update(request);
        }
    }
}