
namespace EuyunMakkah.Domain.Common.IUnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        
        Task<bool> SaveChangesAsync();

        Task<bool> StartTransactionAsync();

        Task<bool> CommitAsync();

        Task<bool> RollbackAsync();
    }
}
