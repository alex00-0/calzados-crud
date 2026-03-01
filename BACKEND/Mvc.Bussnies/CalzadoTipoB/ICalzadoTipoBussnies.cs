using DtoModel.Calzado;

namespace Mvc.Bussnies.CalzadoTipoB
{
    public interface ICalzadoTipoBussnies
    {
        Task<List<CalzadoTipoDto>> GetAll();
    }
}