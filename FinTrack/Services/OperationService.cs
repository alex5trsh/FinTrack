using Azure;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Operation = FinTrack.Models.Operation;

namespace FinTrack.Services
{
    public class OperationService
    {

        private readonly FinTrackContext _context;

        public OperationService(FinTrackContext context)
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
  
            _context.Operations.Update(oldOperation);
            _context.SaveChanges();
            return true;
        }

        public void DeleteOperation(Operation operation)
        {
            // Отменяем эффект операции
            AssignAccounts(operation);
            UpdateAccountBalance(operation, undo: true);

            _context.Operations.Remove(operation);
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
                case TypeOperation.Доход:
                    operation.AccountTo.CurrentBalance += amount;
                    _context.Accounts.Update(operation.AccountTo);
                    break;

                case TypeOperation.Расход:
                    if(operation.AccountFrom.CurrentBalance< operation.Sum && !undo)
                    {
                        return false;
                    }
                    operation.AccountFrom.CurrentBalance -= amount;
                    _context.Accounts.Update(operation.AccountFrom);
                    break;

                case TypeOperation.Перевод:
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
