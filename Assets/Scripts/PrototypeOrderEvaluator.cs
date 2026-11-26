using System;
using System.Collections.Generic;

public enum PrototypeOrder
{
    Daiquiri,
    Flavor,
    Creative
}

public sealed class PrototypeOrderCondition
{
    public string Description { get; }
    public int Weight { get; }
    public bool Met { get; }

    public PrototypeOrderCondition(string description, int weight, bool met)
    {
        Description = description;
        Weight = weight;
        Met = met;
    }
}

public sealed class PrototypeOrderResult
{
    public IReadOnlyList<PrototypeOrderCondition> Conditions { get; }
    public int MatchPercent { get; }
    public decimal BasePayment { get; }
    public decimal Tips { get; }
    public decimal VarietyBonus { get; }
    public decimal CreativeBonus { get; }
    public int TotalPayment { get; }
    public int ReputationChange { get; }

    public PrototypeOrderResult(List<PrototypeOrderCondition> conditions, int reward,
        bool varietyBonus, bool creativeBonus)
    {
        Conditions = conditions.AsReadOnly();
        foreach (var condition in conditions)
            if (condition.Met) MatchPercent += condition.Weight;

        if (MatchPercent >= 50)
        {
            BasePayment = reward * MatchPercent / 100m;
            Tips = MatchPercent == 100 ? reward * 0.2m : 0m;
            VarietyBonus = varietyBonus ? reward * 0.1m : 0m;
            CreativeBonus = creativeBonus ? reward * 0.1m : 0m;
        }

        TotalPayment = (int)Math.Round(BasePayment + Tips + VarietyBonus + CreativeBonus,
            0, MidpointRounding.AwayFromZero);
        ReputationChange = MatchPercent < 75 ? -1 : 0;
    }
}

public static class PrototypeOrderEvaluator
{
    public static PrototypeOrderResult Evaluate(PrototypeOrder order, PrototypeMixture drink)
    {
        var conditions = new List<PrototypeOrderCondition>();
        bool isClassic = drink.RecipeId == "daiquiri" ||
            drink.RecipeId == "mojito" || drink.RecipeId == "berry_fizz";
        int reward;

        switch (order)
        {
            case PrototypeOrder.Daiquiri:
                reward = 15;
                conditions.Add(new PrototypeOrderCondition("Точный состав Daiquiri", 100,
                    drink.RecipeId == "daiquiri"));
                break;
            case PrototypeOrder.Flavor:
                reward = 20;
                conditions.Add(new PrototypeOrderCondition("Сладость 3–5", 40,
                    drink.Sweetness >= 3 && drink.Sweetness <= 5));
                conditions.Add(new PrototypeOrderCondition("Свежесть 1–3", 40,
                    drink.Freshness >= 1 && drink.Freshness <= 3));
                conditions.Add(new PrototypeOrderCondition("Без алкоголя", 20, drink.Strength == 0));
                break;
            case PrototypeOrder.Creative:
                reward = 25;
                int positiveCharacteristics = (drink.Sweetness > 0 ? 1 : 0) +
                    (drink.Acidity > 0 ? 1 : 0) + (drink.Strength > 0 ? 1 : 0) +
                    (drink.Freshness > 0 ? 1 : 0);
                conditions.Add(new PrototypeOrderCondition("Авторский состав", 40, !isClassic));
                conditions.Add(new PrototypeOrderCondition("Не менее трёх разных ингредиентов", 30,
                    drink.DistinctIngredientCount >= 3));
                conditions.Add(new PrototypeOrderCondition("Не менее двух характеристик", 30,
                    positiveCharacteristics >= 2));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(order));
        }

        bool allConditionsMet = true;
        foreach (var condition in conditions)
            allConditionsMet &= condition.Met;

        return new PrototypeOrderResult(conditions, reward, drink.DistinctIngredientCount >= 4,
            !isClassic && allConditionsMet);
    }
}
