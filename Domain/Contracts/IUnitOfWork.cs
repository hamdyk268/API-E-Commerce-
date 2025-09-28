using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IUnitOfWork
    {
        IGenericRopository<TEntity, Tkey> GetRopository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>;
        Task<int> SaveChangesAsync();
    }
}
