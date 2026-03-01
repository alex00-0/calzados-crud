using DbModel.demoDb;
using DtoModel.Calzado;
using Microsoft.EntityFrameworkCore;
using Mvc.Repository.CalzadoRepo.Contratos;
using Mvc.Repository.CalzadoRepo.Mapping;

namespace Mvc.Repository.CalzadoRepo.Implementacion
{
    public class CalzadoRepository : ICalzadoRepository
    {
        private readonly _demoContext _db;

        public CalzadoRepository(_demoContext db)
        {
            _db = db;
        }

        public async Task<CalzadoDto> Create(CalzadoDto request)
        {
            Calzado entity = CalzadoMapping.ToEntity(request);
            await _db.Calzado.AddAsync(entity);
            await _db.SaveChangesAsync();
            return CalzadoMapping.ToDto(entity);
        }

        public async Task Delete(int id)
        {
            await _db.Calzado.Where(x => x.Id == id).ExecuteDeleteAsync();
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public async Task<List<CalzadoDto>> GetAll()
        {
            List<Calzado> data = await _db.Calzado.ToListAsync();
            return CalzadoMapping.ToDtoList(data);
        }

        public async Task<CalzadoDto?> GetById(int id)
        {
            Calzado? entity = await _db.Calzado.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (entity == null) return null;
            return CalzadoMapping.ToDto(entity);
        }

        public async Task<CalzadoDto> Update(CalzadoDto request)
        {
            var entity = await _db.Calzado.FindAsync(request.Id);
            if (entity == null) throw new Exception("Calzado no encontrado");

            entity.IdTipo = request.IdTipo;
            entity.Nombre = request.Nombre;
            entity.Marca = request.Marca;
            entity.Talla = request.Talla;
            entity.Color = request.Color;
            entity.Precio = request.Precio;
            entity.UserUpdate = request.UserUpdate;
            entity.DateUpdate = request.DateUpdate;

            await _db.SaveChangesAsync();
            return CalzadoMapping.ToDto(entity);
        }
    }
}