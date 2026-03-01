using DbModel.demoDb;
using DtoModel.Calzado;
using Microsoft.EntityFrameworkCore;
using Mvc.Repository.CalzadoTipoRepo.Contratos;
using Mvc.Repository.CalzadoTipoRepo.Mapping;

namespace Mvc.Repository.CalzadoTipoRepo.Implementacion
{
    public class CalzadoTipoRepository : ICalzadoTipoRepository
    {
        private readonly _demoContext _db;

        public CalzadoTipoRepository(_demoContext db)
        {
            _db = db;
        }

        public async Task<List<CalzadoTipoDto>> GetAll()
        {
            List<CalzadoTipo> data = await _db.CalzadoTipo.ToListAsync();
            return CalzadoTipoMapping.ToDtoList(data);
        }

        public Task<CalzadoTipoDto> Create(CalzadoTipoDto request) => throw new NotImplementedException();
        public Task Delete(int id) => throw new NotImplementedException();
        public Task<CalzadoTipoDto?> GetById(int id) => throw new NotImplementedException();
        public Task<CalzadoTipoDto> Update(CalzadoTipoDto request) => throw new NotImplementedException();

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}