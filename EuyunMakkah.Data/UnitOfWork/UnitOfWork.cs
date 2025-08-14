using EuyunMakkah.Data.EntityFrameworkCore.Context;
using EuyunMakkah.Domain.Common.IUnitOfWork;
using Microsoft.EntityFrameworkCore.Storage;


namespace EuyunMakkah.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction? _currentTransaction;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> SaveChangesAsync()
        {
            try
            {
                var changes = await _context.SaveChangesAsync();
                return changes > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> StartTransactionAsync()
        {
            try
            {
                if (_currentTransaction != null)
                    return false;

                _currentTransaction = await _context.Database.BeginTransactionAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> CommitAsync()
        {
            try
            {
                if (_currentTransaction == null)
                    return false;

                await _context.SaveChangesAsync();
                await _currentTransaction.CommitAsync();
                CleanupTransaction();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> RollbackAsync()
        {
            try
            {
                if (_currentTransaction == null)
                    return false;

                await _currentTransaction.RollbackAsync();
                CleanupTransaction();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private void CleanupTransaction()
        {
            _currentTransaction?.Dispose();
            _currentTransaction = null;
        }

        public void Dispose()
        {
            try
            {
                _context.Dispose();
                _currentTransaction?.Dispose();
            }
            catch (Exception ex)
            {
                // Handle dispose exception if needed
                throw new Exception($"An error occurred during disposal: {ex.Message}");
            }
        }
    }
}
