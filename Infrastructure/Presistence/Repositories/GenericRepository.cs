using DominLayer.Contracts;
using DominLayer.Contracts.Specifications;
using DominLayer.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.Contexts;
using Presistence.Specifications; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Repositories
{
    internal class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey>
       where TEntity : BaseEntity<TKey>
    {
        private readonly StoreDbContext _dbContext;

        public GenericRepository(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(TEntity entity)
        {
            await _dbContext.Set<TEntity>().AddAsync(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _dbContext.Set<TEntity>().ToListAsync();
        }

        public async Task<TEntity> GetByIdAsync(TKey id)
        {
            return await _dbContext.Set<TEntity>().FindAsync(id);
        }

        public void Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);
        }

        public void Remove(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity> specification)
        {
            return await SpecificationEvaluator
                .GetQuery(_dbContext.Set<TEntity>(), specification)
                .ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity> specification)
        {
            return await SpecificationEvaluator
                .GetQuery(_dbContext.Set<TEntity>(), specification)
                .FirstOrDefaultAsync();
        }

        public async Task<int> CountAsync(ISpecification<TEntity> specification)
        {
            return await SpecificationEvaluator
                .GetQuery(_dbContext.Set<TEntity>(), specification)
                .CountAsync();
        }
    }
}
