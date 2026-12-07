using Microsoft.EntityFrameworkCore.Storage;
using WolverineRabbitMQ.Application.Interfaces.Repositories;
using WolverineRabbitMQ.Domain.Abstractions;
using WolverineRabbitMQ.Infrastructure.DBContext;
using WolverineRabbitMQ.Infrastructure.Repositories;

namespace WolverineRabbitMQ.Infrastructure.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDBContext _context;
        private readonly Dictionary<Type, object> _repositories = new();
        private IDbContextTransaction? _transaction;

        public UnitOfWork(ApplicationDBContext context)
        {
            _context = context;
        }

        // ---------------------------------
        // GENERIC REPOSITORY
        // ---------------------------------

        public IGenericRepository<TEntity> Repository<TEntity>()
            where TEntity : Entity
        {
            var type = typeof(TEntity);

            if (!_repositories.TryGetValue(type, out var repository))
            {
                repository = new GenericRepository<TEntity>(_context);

                _repositories.Add(type, repository);
            }

            return (IGenericRepository<TEntity>)repository;
        }

        // ---------------------------------
        // SAVE CHANGES
        // ---------------------------------

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        // ---------------------------------
        // BEGIN TRANSACTION
        // ---------------------------------

        public async Task BeginTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
                throw new InvalidOperationException(
                    "A transaction is already active.");

            _transaction = await _context.Database
                .BeginTransactionAsync(cancellationToken);
        }

        // ---------------------------------
        // COMMIT TRANSACTION
        // ---------------------------------

        public async Task CommitTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
                throw new InvalidOperationException(
                    "No active transaction.");

            try
            {
                await _context.SaveChangesAsync(cancellationToken);

                await _transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await _transaction.RollbackAsync(cancellationToken);
                throw;
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        // ---------------------------------
        // ROLLBACK TRANSACTION
        // ---------------------------------

        public async Task RollbackTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
                throw new InvalidOperationException(
                    "No active transaction.");

            try
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        // ---------------------------------
        // DISPOSE
        // ---------------------------------

        public async ValueTask DisposeAsync()
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }

            // DbContext'in dispose işlemini DI Container yönetir.
        }
    }
}
