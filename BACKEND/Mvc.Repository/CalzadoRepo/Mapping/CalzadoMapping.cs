using DbModel.demoDb;
using DtoModel.Calzado;

namespace Mvc.Repository.CalzadoRepo.Mapping
{
    public static class CalzadoMapping
    {
        public static CalzadoDto ToDto(this Calzado calzado)
        {
            return new CalzadoDto
            {
                Id = calzado.Id,
                IdTipo = calzado.IdTipo,
                Nombre = calzado.Nombre,
                Marca = calzado.Marca,
                Talla = calzado.Talla,
                Color = calzado.Color,
                Precio = calzado.Precio,
                UserCreate = calzado.UserCreate,
                UserUpdate = calzado.UserUpdate,
                DateCreated = calzado.DateCreated,
                DateUpdate = calzado.DateUpdate
            };
        }

        public static Calzado ToEntity(this CalzadoDto dto)
        {
            return new Calzado
            {
                Id = dto.Id,
                IdTipo = dto.IdTipo,
                Nombre = dto.Nombre,
                Marca = dto.Marca,
                Talla = dto.Talla,
                Color = dto.Color,
                Precio = dto.Precio,
                UserCreate = dto.UserCreate,
                UserUpdate = dto.UserUpdate,
                DateCreated = dto.DateCreated,
                DateUpdate = dto.DateUpdate
            };
        }

        public static List<CalzadoDto> ToDtoList(this List<Calzado> lista)
            => lista.Select(c => c.ToDto()).ToList();

        public static List<Calzado> ToEntityList(this List<CalzadoDto> lista)
            => lista.Select(c => c.ToEntity()).ToList();
    }
}