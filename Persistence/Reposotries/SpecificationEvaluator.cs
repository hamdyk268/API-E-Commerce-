using Domain.Contracts;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Reposotries
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, Tkey> (IQueryable<TEntity> inputQuery, ISpecification<TEntity, Tkey> specification )
            where TEntity : BaseEntity<Tkey>
        {
            var query = inputQuery; //تعتبر شايله الجزء دا عندي   _ dbcontext.set<TEntity>()   base Entity 
            if (specification.Criteria != null)
                query = query.Where(specification.Criteria); //_dbcontext.set<Entity>().where (p=>p.Id==1) جزء where

            //foreach(var include in specification.IncludeExpression)
            //{
            //    query = query.Include(include);
            //}
            //_dbcontext.set<TEntity>().where(p=>p .id ==).include(p=>p.producttype).include(p=>p.productBrand);
            query = specification.IncludeExpression.Aggregate(query,
                (currentQuery, include) => currentQuery.Include(include));
            //_dbcontext.set<TEntity>().where(p=>p .id ==).include(p=>p.producttype).include(p=>p.productBrand);
            if(specification.OrderBy != null)
                query = query.OrderBy(specification.OrderBy);
            else if(specification.OrderByDescending  != null)
                query= query.OrderByDescending(specification.OrderByDescending);

            if(specification.IsPaginated)
                query=query.Skip(specification.Skip).Take(specification.Take);
            return query;


        }
    }
}
