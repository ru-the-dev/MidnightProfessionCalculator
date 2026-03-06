namespace MidnightProfessionCalculator;

public class Item
{
    public ItemId Id { get; init; }
    public string Name { get; init; }
    public List<double> Price { get; init; }

    public Item(ItemId id, string name, params double[]? rankPrices)
    {
        Id = id;
        Name = name;
        Price = rankPrices?.ToList() ?? new List<double>();
    }
}