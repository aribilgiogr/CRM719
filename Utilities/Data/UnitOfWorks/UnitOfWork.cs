using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using Utilities.Data.Repositories;
using Utilities.Models;

namespace Utilities.Data.UnitOfWorks
{
    public class UnitOfWork<TContext>(TContext context) : IUnitOfWork<TContext> where TContext : DbContext
    {
        public TContext Context => context;

        public async Task<Reply> CommitAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await context.SaveChangesAsync(cancellationToken);
                return Reply.Success();
            }
            catch (Exception ex)
            {
                return Reply.Fail(ex.Message);
            }
        }

        public async ValueTask DisposeAsync() => await context.DisposeAsync();

        private readonly ConcurrentDictionary<Type, object> repositories = [];
        public IRepository<TEntity> GetRepository<TEntity>() where TEntity : class
        {
            return (IRepository<TEntity>)repositories.GetOrAdd(typeof(TEntity), _ => new Repository<TEntity>(context));
        }
    }
}