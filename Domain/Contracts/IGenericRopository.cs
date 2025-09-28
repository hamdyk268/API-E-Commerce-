using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IGenericRopository<TEntity , TKey> where TEntity : BaseEntity<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity,TKey> specification);

        Task<TEntity> GetByIdAsync(TKey id);
        Task<TEntity> GetByIdAsync(ISpecification<TEntity,TKey> specification);

        Task AddAsync(TEntity entity);
        void Update (TEntity entity);   
        void Remove (TEntity entity);
        Task<int> Countasync(ISpecification<TEntity, TKey> specification); 

    }
}
