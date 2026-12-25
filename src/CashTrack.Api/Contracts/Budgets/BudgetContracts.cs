namespace CashTrack.Api.Contracts.Budgets;

// "init" means the value can be set only while the object is being created. Afterwards it can't be changed
//unless creating another object to change it.
public class SetBudgetRequest
{
    public required decimal Amount { get; init; }
}

public record BudgetResponse(int Year, int Month, decimal Amount);