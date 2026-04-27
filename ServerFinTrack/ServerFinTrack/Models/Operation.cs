using FinTrackLibrary.Models.Enums;

namespace ServerFinTrack.Models
{
    public class Operation
    {
        public int Id { get; private set; }

        public int FamilyMemberId { get; set; }

        public DateTime Date { get; set; }

        public TypeOperation Type { get; set; }

        public int? CategoryId { get; set; }

        public decimal Sum { get; set; }

        public int? AccountFromId { get; set; }

        public int? AccountToId { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public FamilyMember? FamilyMember { get; set; }

        public Category? Category { get; set; }

        public Account? AccountFrom { get; set; }

        public Account? AccountTo { get; set; }

        public Operation()
        {

        }

        public Operation(int familyMemberId, DateTime date, TypeOperation type, int? categoryId, decimal sum,
            int? accountFromId, int? accountToId, string? description, DateTime createdAt, DateTime updatedAt)
        {
            FamilyMemberId = familyMemberId;
            Date = date;
            Type = type;
            Sum = sum;
            Description = description;
            if (type == TypeOperation.Income)
            {
                AccountFromId = null;
                AccountToId = accountToId;
                CategoryId = categoryId;
            }
            if (type == TypeOperation.Expense)
            {
                AccountFromId = accountFromId;
                AccountToId = null;
                CategoryId = categoryId;
            }
            if (type == TypeOperation.Transfer)
            {
                AccountFromId = accountFromId;
                AccountToId = accountToId;
                CategoryId = null;
            }
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public void CopyOperation(Operation operation)
        {
            FamilyMemberId = operation.FamilyMemberId;
            Date = operation.Date;
            Type = operation.Type;
            Sum = operation.Sum;
            Category = operation.Category;
            AccountFromId = operation.AccountFromId;
            AccountToId = operation.AccountToId;
            Description = operation.Description;
            CreatedAt = operation.CreatedAt;
        }

        public void DeleteOperation()
        {
            IsDeleted = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
