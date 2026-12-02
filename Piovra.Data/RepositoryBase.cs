using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Piovra.Data;

public abstract class RepositoryBase<T, TIdentity> : IRepository<T, TIdentity>
    where T : class, IEntity<TIdentity>
    where TIdentity : IEquatable<TIdentity> {

    protected readonly UnitOfWork _unitOfWork;

    protected RepositoryBase(UnitOfWork unitOfWork) {
        _unitOfWork = Requires.NotNull(unitOfWork);
    }

    public Task<T?> GetByIdAsync(TIdentity id, CancellationToken ct = default)
        => Set().FindAsync([id], ct).AsTask();

    public Task<List<T>> GetAllAsync(CancellationToken ct = default) => Set().ToListAsync(ct);

    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        => Set().Where(predicate).ToListAsync(ct);

    public Task AddAsync(T entity, CancellationToken ct = default)
        => Set().AddAsync(entity, ct).AsTask();

    public async Task RemoveAsync(T entity, CancellationToken ct = default) {
        var existing = await Set().FindAsync([entity.Id], ct);
        if (existing is not null) {
            Set().Remove(existing);
        }
    }

    protected DbSet<T> Set() => _unitOfWork.Context.Set<T>();
}
