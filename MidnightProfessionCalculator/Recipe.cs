namespace MidnightProfessionCalculator;




public class Recipe
{
    public required Item Result { get; init; }
    public required List<(Item Item, int Quantity)> Costs { get; init; }

    public float CraftingTime { get; init; } = 3f;

    public const float ResourcefullnessCoefficient = 0.111111f;

    public CraftingResult Craft(int quantity, ProfessionStats stats, bool consumeAllResources = true)
    {
        Dictionary<ItemId, int> totalResourcefulnessReturns = new();
        int resourcefulnessProcCount = 0;

        int totalCrafts = 0;

        double resourcefulnessProcChance = stats.Resourcefulness * ResourcefullnessCoefficient * 0.01;
    
        Dictionary<ItemId, int> remainingReagents = Costs.ToDictionary(x => x.Item.Id, x => x.Quantity * quantity);

        while (HasEnoughReagents(remainingReagents))
        {
            if (Random.Shared.NextDouble() < resourcefulnessProcChance)
            {
                resourcefulnessProcCount++;
                var resourcefullnessResult = ProcResourcefulness();

                // insert refunds into returns dictionary, summing with any existing entries
                foreach (var resourcefullnessReagent in resourcefullnessResult)
                {
                    if (consumeAllResources)
                    {
                        // add refunded reagents back to the pool of available reagents for subsequent crafts in this batch 
                        remainingReagents[resourcefullnessReagent.Key] = remainingReagents.GetValueOrDefault(resourcefullnessReagent.Key) + resourcefullnessReagent.Value;
                    }

                    totalResourcefulnessReturns[resourcefullnessReagent.Key] = totalResourcefulnessReturns.GetValueOrDefault(resourcefullnessReagent.Key) + resourcefullnessReagent.Value;
                }
            }

            
            //consume the reagents for this craft
            foreach (var cost in Costs)
            {
                remainingReagents[cost.Item.Id] -= cost.Quantity;
            }
            
            
            ++totalCrafts;
        }


        return new CraftingResult
        {
            Recipe = this,
            InitialCrafts = quantity,
            TotalCrafts = totalCrafts,
            ResourcefulnessProcCount = resourcefulnessProcCount,
            TotalResourcefulnessReturns = totalResourcefulnessReturns,
            RemainingReagents = remainingReagents
        };
    }

    private Dictionary<ItemId, int> ProcResourcefulness()
    {
        const float refundRate = 0.44f;

        // 1) Total reagent units
        int totalReagents = Costs.Sum(x => x.Quantity);

        // 2) Refund count (floor) 
        float exactRefunds = totalReagents * refundRate;
        int refundsToRoll = (int)Math.Floor(exactRefunds);
        
        // 2b) Handle fractional refund chance
        if (Random.Shared.NextSingle() < exactRefunds - refundsToRoll)
            ++refundsToRoll;

        // 3) Build per-unit pool so draws are quantity-weighted and no-replacement
        List<ItemId> pool = Costs
            .SelectMany(x => Enumerable.Repeat(x.Item.Id, x.Quantity))
            .ToList();

        Dictionary<ItemId, int> refunds = new();
        
        int remainingPoolSize = pool.Count;
        for (int i = 0; i < refundsToRoll && remainingPoolSize > 0; i++)
        {
            int index = Random.Shared.Next(remainingPoolSize);
            ItemId id = pool[index];

            // Remove the drawn item from the pool by swapping it with the last item and decrementing the effective size
            pool[index] = pool[remainingPoolSize - 1];

            remainingPoolSize--;
            
            refunds[id] = refunds.GetValueOrDefault(id) + 1;
        }

        return refunds;
    }

    private bool HasEnoughReagents(Dictionary<ItemId, int> availableReagents)
    {
        return Costs.All(cost => availableReagents.GetValueOrDefault(cost.Item.Id, 0) >= cost.Quantity);
    }
}