namespace MidnightProfessionCalculator;

public struct CraftingResult
{
    public Recipe Recipe { get; init; }
    public int InitialCrafts { get; init; }
    public int TotalCrafts { get; init; }
    public int ResourcefulnessProcCount { get; init; }
    


    public Dictionary<ItemId, int> TotalResourcefulnessReturns { get; init; }
    public Dictionary<ItemId, int> RemainingReagents { get; init; }

    public List<(Item Item, int Quantity)> GetTotalReagents()
    {
        var totalCrafts = TotalCrafts;

        return Recipe.Costs.Select(cost => (cost.Item, cost.Quantity * totalCrafts)).ToList();
    }

    public List<(Item Item, int Quantity)> GetInitialReagents()
    {
        var initialCrafts = InitialCrafts;

        return Recipe.Costs.Select(cost => (cost.Item, cost.Quantity * initialCrafts)).ToList();
    }

    public double GetInitialReagentsValue()
    {
        return GetInitialReagents().Sum(x => x.Item.Price[0] * x.Quantity);
    }

    public double GetTotalReagentsValue()
    {
        return GetTotalReagents().Sum(x => x.Item.Price[0] * x.Quantity);
    }

    public double GetRemainingReagentsValue()
    {
        return RemainingReagents.Sum(x => Database.Items[x.Key].Price[0] * x.Value);
    }

    public override string ToString()
    {
        
        var totalCostsLines = string.Join(
            "\n",
            GetTotalReagents().Select(cost => $"\t- {cost.Item.Name} x{cost.Quantity}")
        );

        var initialCostsLines = string.Join(
            "\n",
            GetInitialReagents().Select(cost => $"\t- {cost.Item.Name} x{cost.Quantity}")
        );

        var totalReturnsLines = string.Join(
            "\n",
            TotalResourcefulnessReturns.Select(x => $"\t- {Database.Items[x.Key].Name} x{x.Value}")
        );

        var remainingReturnsLines = string.Join(
            "\n",
            RemainingReagents.Select(x => $"\t- {Database.Items[x.Key].Name} x{x.Value}")
        );

        var initialReagentsValue = GetInitialReagentsValue();
        var totalReagentsValue = GetTotalReagentsValue();
        var remainingReagentsValue = GetRemainingReagentsValue();

        return
        $"""
        Crafting Results for {Recipe.Result.Name}:
            Initial Crafts: {InitialCrafts}
            Initial Reagents:
            {initialCostsLines}
            Initial Reagents Value: {initialReagentsValue:N2}g

            Total Crafts: {TotalCrafts}
            Total Reagents:
            {totalCostsLines}
            Total Reagents Value: {totalReagentsValue:N2}g
            
            
            Total Resourcefulness Returns (over {ResourcefulnessProcCount} procs):
            {totalReturnsLines}
            Remaining Resourcefulness Returns:
            {remainingReturnsLines}
            Remaining Reagents Value: {remainingReagentsValue:N2}g

            Total Crafting time: {TimeSpan.FromSeconds(TotalCrafts * Recipe.CraftingTime)}
            ============================
            Total Profit/Loss: {totalReagentsValue - initialReagentsValue + remainingReagentsValue:N2}g 
        """;
    }

}