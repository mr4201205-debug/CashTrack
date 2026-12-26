using CashTrack.Core.Entities;
using CashTrack.Core.Enums;

namespace CashTrack.Tests.Domain;

public class ExpenseLifecycleTests
{
    private static Expense NewCashExpense() =>
        Expense.Create(Guid.NewGuid(), 5m, PaymentMethod.Cash, Category.Other,
                       new DateOnly(2027, 1, 5), description: null, card: null);

    [Fact]
    public void Delete_marks_the_expense_and_a_second_delete_keeps_the_first_timestamp()
    {
        var expense = NewCashExpense();
        var firstDelete = new DateTime(2027, 1, 6, 12, 0, 0, DateTimeKind.Utc);

        expense.Delete(firstDelete);
        expense.Delete(firstDelete.AddHours(1));   // should be ignored

        Assert.True(expense.IsDeleted);
        Assert.Equal(firstDelete, expense.DeletedAtUtc);
    }

    [Fact]
    public void Restore_undoes_a_delete()
    {
        var expense = NewCashExpense();
        expense.Delete(DateTime.UtcNow);

        expense.Restore();

        Assert.False(expense.IsDeleted);
        Assert.Null(expense.DeletedAtUtc);
    }
}