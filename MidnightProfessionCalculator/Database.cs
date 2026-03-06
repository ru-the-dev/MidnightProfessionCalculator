namespace MidnightProfessionCalculator;


public static class Database
{
    public static Dictionary<ItemId, Item> Items { get; private set; } = null!;
    public static Dictionary<ItemId, Recipe> Recipes { get; private set; } = null!;

    public static void Initialize()
    {
        InitializeItems();
        InitializeRecipes();
    }


    private static void InitializeItems()
    {
        Items = new Dictionary<ItemId, Item>();

        AddItem(new Item(ItemId.CourtlyWrists, "Courtly Wrists"));
        AddItem(new Item(ItemId.SilverleafThread, "Silverleaf Thread", 0.07));
        AddItem(new Item(ItemId.BrightLinenBolt, "Bright Linen Bolt", 23));
    }

    private static void InitializeRecipes()
    {
        Recipes = new Dictionary<ItemId, Recipe>();

        AddRecipe
        (
            new Recipe
            {
                Result = Items[ItemId.CourtlyWrists],
                Costs = new List<(Item Item, int Quantity)>
                {
                    (Items[ItemId.SilverleafThread], 2),
                    (Items[ItemId.BrightLinenBolt], 2)
                }
            }
        );
    }


    private static void AddItem(Item item)
    {
        Items.Add(item.Id, item);
    }

    private static void AddRecipe(Recipe recipe)
    {
        Recipes.Add(recipe.Result.Id, recipe);
    }

}