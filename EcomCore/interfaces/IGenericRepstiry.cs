using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Ecom.Core.interfaces
{
    public interface IGenericRepstiry<T> where T : class // Generic repository interface for CRUD operations on entities of type T
    {
        Task<IReadOnlyList<T>> GetAllAsync();

        Task<T> GetByIdAsync(int id);

        Task<IReadOnlyList<T>> GetAllAsync(params Expression<Func<T, Object>>[] include); // input T , ouput object.img   type of aarey
        Task<T> GetByIdAsync(int id, params Expression<Func<T, object>>[] include); 

        Task AddAsync(T entity); //void 

        Task UpdateAsync(T entity);

        Task DeleteAsync(int id );
    }
}
