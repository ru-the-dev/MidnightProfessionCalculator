namespace MidnightProfessionCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Database.Initialize();

            var wristRecipe = Database.Recipes[ItemId.CourtlyWrists];

            var stats = new ProfessionStats
            {
                Resourcefulness = 257
            };

            var result = wristRecipe.Craft(1000, stats, true);

            Console.WriteLine(result);
        }
    }
}