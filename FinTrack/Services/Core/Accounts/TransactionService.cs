using FinTrack.Data;
using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using Operation = FinTrack.Models.Operation;

namespace FinTrack.Services.Core.Accounts
{
    public class TransactionService
    {

        private readonly FinTrackContext _context;

        public TransactionService(FinTrackContext context)
        {
            _context = context;
        }

        public bool AddOperation(Operation operation)
        {
            AssignAccounts(operation);
            if (!UpdateAccountBalance(operation, undo: false))
            {
                return false;
            }

            operation.UpdatedAt = DateTime.UtcNow;
            _context.Operations.Add(operation);
            _context.SaveChanges();
            return true;
        }

        public bool UpdateOperation(Operation oldOperation, Operation newOperation)
        {
            AssignAccounts(oldOperation);
            // ВЕРНУТЬ баланс по старой операции
            UpdateAccountBalance(oldOperation, undo: true);

            // ПРИМЕНИТЬ баланс по новой операции
            oldOperation.CopyOperation(newOperation);
            if (!UpdateAccountBalance(oldOperation, undo: false))
            {
                return false;
            }

            oldOperation.UpdatedAt = DateTime.UtcNow;
            _context.Operations.Update(oldOperation);           
            _context.SaveChanges();
            return true;
        }

        public void DeleteOperation(Operation operation)
        {
            // Отменяем эффект операции
            AssignAccounts(operation);
            UpdateAccountBalance(operation, undo: true);

            if (operation.SyncState == SyncState.Created)
            {
                _context.Operations.Remove(operation);
            }
            else
            {
                operation.SyncState = SyncState.Deleted;
                operation.UpdatedAt = DateTime.UtcNow;
                _context.Operations.Update(operation);
            }

            _context.SaveChanges();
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
                    if(operation.AccountFrom.CurrentBalance< operation.Sum && !undo)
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
            if (operation.AccountFrom == null && operation.AccountFromId!=null)
            {
                var AccountFromOld = _context.Accounts.Find(operation.AccountFromId);
                operation.AccountFrom = AccountFromOld;
            }

            if (operation.AccountToId != null && operation.AccountToId!=null)
            {
                var AccountToOld = _context.Accounts.Find(operation.AccountToId);

                operation.AccountTo = AccountToOld;
            }

        }
    }

}
