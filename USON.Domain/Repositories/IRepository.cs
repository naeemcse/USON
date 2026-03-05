using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using USON.Domain.Entities;

namespace USON.Domain.Repositories
{
    public interface IRepository<TEntity, TKey> where TEntity : class, IEntity<TKey> where TKey : IComparable
    {
        void Add(TEntity entity);
        Task AddAsync(TEntity entity);
        void Edit(TEntity entity);
        void Delete(TKey id);
        Task DeleteAsync(TKey id);
        IList<TEntity> GetAll();
        Task<IList<TEntity>> GetAllAsync();
        TEntity? GetById(TKey id);
        Task<TEntity?> GetByIdAsync(TKey id);
        IQueryable<TEntity> GetQueryable();
    }
}
