using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ErpNLayer.Core.Repositories
{
    public interface IRepository<TEntity> where TEntity:class
    {
        Task<TEntity> GetByIdAsync(int id);
        Task<IEnumerable<TEntity>> GetAllAsync();
    }
}
