using Microsoft.EntityFrameworkCore;
using Utilities.Data.Repositories;
using Utilities.Models;

namespace Utilities.Data.UnitOfWorks
{
    public interface IUnitOfWork<TContext> : IAsyncDisposable where TContext : DbContext
    {
        TContext Context { get; }

        IRepository<TEntity> GetRepository<TEntity>() where TEntity : class;
        Task<Reply> CommitAsync(CancellationToken cancellationToken = default);
    }
}
