using DbModel.demoDb;
using DtoModel.Calzado;

namespace Mvc.Repository.CalzadoTipoRepo.Mapping
{
    public static class CalzadoTipoMapping
    {
        public static CalzadoTipoDto ToDto(this CalzadoTipo tipo)
        {
            return new CalzadoTipoDto
            {
                Id = tipo.Id,
                Codigo = tipo.Codigo,
                Descripcion = tipo.Descripcion,
                UserCreate = tipo.UserCreate,
                UserUpdate = tipo.UserUpdate,
                DateCreated = tipo.DateCreated,
                DateUpdate = tipo.DateUpdate
            };
        }

        public static CalzadoTipo ToEntity(this CalzadoTipoDto dto)
        {
            return new CalzadoTipo
            {
                Id = dto.Id,
                Codigo = dto.Codigo,
                Descripcion = dto.Descripcion,
                UserCreate = dto.UserCreate,
                UserUpdate = dto.UserUpdate,
                DateCreated = dto.DateCreated,
                DateUpdate = dto.DateUpdate
            };
        }

        public static List<CalzadoTipoDto> ToDtoList(this List<CalzadoTipo> lista)
            => lista.Select(t => t.ToDto()).ToList();
    }
}