using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DominLayer.Models;

namespace DominLayer.Contracts
{
    public interface IUnitOfWork
    {
        // Gets a repository for any entity dynamically
        IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>()
            where TEntity : BaseEntity<TKey>;

        // Saves all changes made across all repositories at once
        Task<int> SaveChangesAsync();
    }
}