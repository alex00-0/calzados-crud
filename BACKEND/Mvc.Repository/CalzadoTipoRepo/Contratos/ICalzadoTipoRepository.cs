using DtoModel.Calzado;
using Mvc.Repository.General.Contratos;

namespace Mvc.Repository.CalzadoTipoRepo.Contratos
{
    public interface ICalzadoTipoRepository : ICrudRepository<CalzadoTipoDto>, IDisposable
    {
    }
}