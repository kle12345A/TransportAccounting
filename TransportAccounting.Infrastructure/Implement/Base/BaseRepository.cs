using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Application.Interface.Base;
using TransportAccounting.Domain.Entities.BaseEntities;
using TransportAccounting.Infrastructure.Context;

namespace TransportAccounting.Infrastructure.Implement.Base
{
    public class BaseRepository<T> : IBaseRepository<T> 
    {
        private readonly TransportDbContext _context;
        private readonly DbSet<T> _dbSet;

        public BaseRepository(TransportDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _dbSet.FindAsync(id);
            if(entity != null)
            {
                entity.IsDeleted = true;
                await _context.SaveChangesAsync();
            }   
            
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
              await _dbSet.ToListAsync();
              return _dbSet.Where(e => !e.IsDeleted);
        }

        public async Task<T> GetByIdAsync(Guid id)
        {
            return await _dbSet.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();

        }
    }
}
