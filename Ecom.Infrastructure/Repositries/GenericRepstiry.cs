using Ecom.Core.interfaces;
using Ecom.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Ecom.Infrastructure.Repositries
{
    public class GenericRepstiry<T> : IGenericRepstiry<T> where T : class
    {
        private readonly AppDbContext _context;
        public GenericRepstiry(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<T>().Remove(entity); //Set<T>() is used to get the DbSet for the entity type T
                await _context.SaveChangesAsync();
            }

        }

        public async Task<IReadOnlyList<T>> GetAllAsync()  => await _context.Set<T>().AsNoTracking().ToListAsync();



        public async Task<IReadOnlyList<T>> GetAllAsync(params Expression<Func<T, object>>[] include)
        {
            var query = _context.Set<T>().AsQueryable();

            foreach (var item in include)
            {
                query = query.Include(item);
            }

            return await query.ToListAsync();
        }
        
        
        public async Task<T> GetByIdAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            return entity;
        }

        public async Task<T> GetByIdAsync(int id, params Expression<Func<T, object>>[] include)
        {
           IQueryable<T> query = _context.Set<T>(); //give me the queryable of the entity type T
            foreach (var item in include)
            {
                query = query.Include(item);
            }
             var entity = await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
             return entity;
        }
        public Task UpdateAsync(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            return _context.SaveChangesAsync();
        }
    }
}
