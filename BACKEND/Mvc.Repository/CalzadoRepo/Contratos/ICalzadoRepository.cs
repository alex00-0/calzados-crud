using DtoModel.Calzado;
using Mvc.Repository.General.Contratos;

namespace Mvc.Repository.CalzadoRepo.Contratos
{
    public interface ICalzadoRepository : ICrudRepository<CalzadoDto>, IDisposable
    {
    }
}