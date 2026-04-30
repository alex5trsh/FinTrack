using FinTrackLibrary.Models.Enums;
using ServerFinTrack.Data;
using Operation = ServerFinTrack.Models.Operation;

namespace ServerFinTrack.Services
{
    public class TransactionService
    {
        private readonly ServerFinTrackContext _context;

        public TransactionService(ServerFinTrackContext context)
        {
            _context = context;
        }

        public async Task<bool> AddOperationAsync(Operation operation)
        {
            AssignAccounts(operation);
            if (!UpdateAccountBalance(operation, undo: false))
            {
                return false;
            }

            _context.Operations.Add(operation);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<DateTime?> UpdateOperationAsync(Operation oldOperation, Operation newOperation)
        {
            AssignAccounts(oldOperation);
            // ВЕРНУТЬ баланс по старой операции
            UpdateAccountBalance(oldOperation, undo: true);

            // ПРИМЕНИТЬ баланс по новой операции
            oldOperation.CopyOperation(newOperation);
            if (!UpdateAccountBalance(oldOperation, undo: false))
            {
                return null;
            }
            oldOperation.UpdatedAt = DateTime.UtcNow;
            _context.Operations.Update(oldOperation);
            await _context.SaveChangesAsync();
            return oldOperation.UpdatedAt;
        }

        public async Task<bool> DeleteOperationAsync(Operation operation)
        {
            // Отменяем эффект операции
            AssignAccounts(operation);
            if(!UpdateAccountBalance(operation, undo: true))
            {
                return false;
            }
            operation.IsDeleted = true;
            operation.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        private bool UpdateAccountBalance(Operation operation, bool undo)
        {
            decimal amount;
            if (undo)
            {
                amount = -operation.Sum;
            }
            else
            {
                amount = operation.Sum;
            }

            switch (operation.Type)
            {
                case TypeOperation.Income:
                    operation.AccountTo.CurrentBalance += amount;
                    _context.Accounts.Update(operation.AccountTo);
                    break;

                case TypeOperation.Expense:
                    if (operation.AccountFrom.CurrentBalance < operation.Sum && !undo)
                    {
                        return false;
                    }
                    operation.AccountFrom.CurrentBalance -= amount;
                    _context.Accounts.Update(operation.AccountFrom);
                    break;

                case TypeOperation.Transfer:
                    if (operation.AccountFrom.CurrentBalance < operation.Sum && !undo)
                    {
                        return false;
                    }
                    operation.AccountFrom.CurrentBalance -= amount;
                    operation.AccountTo.CurrentBalance += amount;
                    _context.Accounts.Update(operation.AccountFrom);
                    _context.Accounts.Update(operation.AccountTo);
                    break;
            }
            return true;
        }

        private void AssignAccounts(Operation operation)
        {
            if (operation.AccountFrom == null && operation.AccountFromId != null)
            {
                var AccountFromOld = _context.Accounts.Find(operation.AccountFromId);
                operation.AccountFrom = AccountFromOld;
            }

            if (operation.AccountToId != null && operation.AccountToId != null)
            {
                var AccountToOld = _context.Accounts.Find(operation.AccountToId);

                operation.AccountTo = AccountToOld;
            }

        }
    }
}
