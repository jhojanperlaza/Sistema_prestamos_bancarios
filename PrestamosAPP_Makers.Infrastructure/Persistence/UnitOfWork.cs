using Microsoft.EntityFrameworkCore.Storage;
using PrestamosAPP_Makers.Application.Abstractions;

namespace PrestamosAPP_Makers.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;
        public UnitOfWork(AppDbContext db) => _db = db;

        public Task<int> SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);

        public async Task<IDisposable> BeginTransactionAsync(CancellationToken ct)
        {
            var tx = await _db.Database.BeginTransactionAsync(ct);
            return new TxWrapper(tx);
        }

        private sealed class TxWrapper : IDisposable
        {
            private readonly IDbContextTransaction _tx;
            public TxWrapper(IDbContextTransaction tx) => _tx = tx;
            public void Dispose() { _tx.Commit(); _tx.Dispose(); }
        }
    }
}
