using System.Collections.Generic;

public sealed class PrototypeMixture
{
    private readonly Dictionary<string, int> ingredients;

    public int Sweetness { get; private set; }
    public int Acidity { get; private set; }
    public int Strength { get; private set; }
    public int Freshness { get; private set; }
    public bool IsLiquid { get; private set; }
    public int IngredientCount { get; private set; }
    public int DistinctIngredientCount => ingredients.Count;

    public PrototypeMixture(IngredientDefinition ingredient)
    {
        ingredients = new Dictionary<string, int> { { ingredient.id, 1 } };
        Sweetness = ingredient.sweetness;
        Acidity = ingredient.acidity;
        Strength = ingredient.strength;
        Freshness = ingredient.freshness;
        IsLiquid = ingredient.isLiquid;
        IngredientCount = 1;
    }

    private PrototypeMixture(PrototypeMixture first, PrototypeMixture second)
    {
        ingredients = new Dictionary<string, int>(first.ingredients);
        foreach (var entry in second.ingredients)
        {
            ingredients.TryGetValue(entry.Key, out int existing);
            ingredients[entry.Key] = existing + entry.Value;
        }

        Sweetness = first.Sweetness + second.Sweetness;
        Acidity = first.Acidity + second.Acidity;
        Strength = first.Strength + second.Strength;
        Freshness = first.Freshness + second.Freshness;
        IsLiquid = first.IsLiquid || second.IsLiquid;
        IngredientCount = first.IngredientCount + second.IngredientCount;
    }

    public static PrototypeMixture Combine(PrototypeMixture first, PrototypeMixture second)
    {
        return new PrototypeMixture(first, second);
    }

    public int Count(string ingredientId)
    {
        return ingredients.TryGetValue(ingredientId, out int count) ? count : 0;
    }

    public string RecipeId
    {
        get
        {
            if (Matches("lime", "sugar")) return "lime_syrup";
            if (Matches("strawberry", "sugar")) return "berry_syrup";
            if (Matches("rum", "lime", "sugar")) return "daiquiri";
            if (Matches("rum", "lime", "sugar", "mint", "soda")) return "mojito";
            if (Matches("strawberry", "sugar", "soda")) return "berry_fizz";
            return null;
        }
    }

    private bool Matches(params string[] recipe)
    {
        if (IngredientCount != recipe.Length || DistinctIngredientCount != recipe.Length)
            return false;

        foreach (string ingredientId in recipe)
            if (Count(ingredientId) != 1)
                return false;
        return true;
    }
}
