using Domain.Contracts;
using Domain.Models;
using Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Reposotries
{
    public class UnitOfWork(StoreDbContext _dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = []; 
        public IGenericRopository<TEntity, Tkey> GetRopository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
            //Get Type Name => product ...Entity 
            var typeName = typeof(TEntity).Name;
            //Dic <string , object > ====>string key [name of entity ],object from genaric repositery of Entity
            //                                          product       , GenaricReposatory<product>
            if (_repositories.ContainsKey(typeName)) 
                return (IGenericRopository<TEntity, Tkey>)_repositories[typeName];

            else
            {
                //create object 
                var repo = new GenericRepository<TEntity, Tkey>(_dbContext);
                //store object in dic 
                //_repositories.Add(typeName, repo);
                _repositories[typeName] = repo;
                //return object 
                return repo;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
           return await _dbContext.SaveChangesAsync();
        }
    }
}
