namespace CashTrack.Infrastructure.Persistence;

// Named filters let us lift one filter without lifting the others.
public static class QueryFilterNames
{
    // Limits rows to the logged-in user so that user A can't undo user B's expenses.
    public const string Tenant = "Tenant";

    // Hides soft-deleted rows. The undo and purge features lift only this one.
    public const string SoftDelete = "SoftDelete";
}