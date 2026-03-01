using DtoModel.Calzado;

namespace Mvc.Bussnies.CalzadoB
{
    public interface ICalzadoBussnies
    {
        Task<List<CalzadoDto>> GetAll();
        Task<CalzadoDto?> GetById(int id);
        Task<CalzadoDto> Create(CalzadoDto request);
        Task<CalzadoDto?> Update(CalzadoDto request);
        Task Delete(int id);
    }
}