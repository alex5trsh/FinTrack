using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;

namespace FinTrack.Models
{
    public class Operation
    {
        public int Id { get; private set; }

        public int? ServerId { get; set; }

        public int UserId { get; set; }

        public int ServerUserId { get; set; }

        public DateTime Date { get; set; }

        public TypeOperation Type { get; set; }

        public int? CategoryId { get; set; }

        public int? ServerCategoryId { get; set; }

        public  decimal Sum { get; set; }

        public int? AccountFromId { get; set; }

        public int? ServerAccountFromId { get; set; }

        public int? AccountToId { get; set; }

        public int? ServerAccountToId { get; set; }

        public string? Description { get; set; }

        public SyncState SyncState { get; set; }

        public DateTime UpdatedAt { get; set; }
        public User? User { get; set; }

        public Category? Category { get; set; }

        public Account? AccountFrom { get; set; }

        public Account? AccountTo { get; set; }

        public Operation()
        {

        }

        public Operation(int userId, DateTime date, TypeOperation type, int? categoryId, decimal sum,
            int accountFromId, int accountToId, string? description)
        {
            UserId = userId;
            Date = date;
            Type = type;            
            Sum = sum;
            Description = description;
            if(type==TypeOperation.Доход)
            {
                AccountFromId = null;
                AccountToId = accountToId;
                CategoryId = categoryId;
            }
            if (type == TypeOperation.Расход)
            {
                AccountFromId = accountFromId;
                AccountToId = null;
                CategoryId = categoryId;
            }
            if(type == TypeOperation.Перевод)
            {
                AccountFromId = accountFromId;
                AccountToId = accountToId;
                CategoryId = null;
            }
        }

        public void CopyOperation(Operation operation)
        {
            UserId = operation.UserId;
            Date = operation.Date;
            Type = operation.Type;
            Sum = operation.Sum;
            Category = operation.Category;
            AccountFromId = operation.AccountFromId;
            AccountToId = operation.AccountToId;
            Description = operation.Description;
            SyncState = operation.SyncState;
        }
    }
}
