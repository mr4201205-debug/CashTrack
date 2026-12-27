using System.Text.Json;
using System.Text.Json.Serialization;
using CashTrack.Core.Enums;

namespace CashTrack.Core.Summaries;

public record PaymentMethodBreakdown(PaymentMethod PaymentMethod, decimal Spent, int Count);
public record CategoryBreakdown(Category Category, decimal Spent, decimal Cashback);
public record CardBreakdown(Guid CardId, string Nickname, decimal Spent, decimal Cashback, int Count);


public record SummaryBreakdown(
    IReadOnlyList<PaymentMethodBreakdown> ByPaymentMethod,
    IReadOnlyList<CategoryBreakdown> ByCategory,
    IReadOnlyList<CardBreakdown> Cards)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public string ToJson() => JsonSerializer.Serialize(this, Options);

    public static SummaryBreakdown FromJson(string json) =>
        JsonSerializer.Deserialize<SummaryBreakdown>(json, Options)
        ?? throw new InvalidOperationException("Summary data is corrupt.");
}