using Microsoft.EntityFrameworkCore;

namespace Piovra.Data;

public abstract class UnitOfWork : IUnitOfWork {
    readonly bool _isOwner;
    protected UnitOfWork(DbContext context, bool isOwner = false) {
        Context = Requires.NotNull(context);
        _isOwner = isOwner;
    }

    public DbContext Context { get; }

    public Task<int> CommitAsync(CancellationToken ct = default) {
        return Context.SaveChangesAsync(ct);
    }

    public void Dispose() {
        if (_isOwner) {
            Context.Dispose();
        }
        GC.SuppressFinalize(this);
    }

    public async ValueTask DisposeAsync() {
        if (_isOwner) {
            await Context.DisposeAsync();
        }
        GC.SuppressFinalize(this);
    }
}
