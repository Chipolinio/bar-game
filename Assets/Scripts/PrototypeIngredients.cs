using System;
using UnityEngine;

[Serializable]
public class IngredientDefinition
{
    public string id;
    public string displayName;
    public bool isLiquid;
    public int sweetness;
    public int acidity;
    public int strength;
    public int freshness;
    public Sprite sprite;

    public IngredientDefinition(string id, string displayName, bool isLiquid,
        int sweetness, int acidity, int strength, int freshness)
    {
        this.id = id;
        this.displayName = displayName;
        this.isLiquid = isLiquid;
        this.sweetness = sweetness;
        this.acidity = acidity;
        this.strength = strength;
        this.freshness = freshness;
    }
}

public class PrototypeIngredients : MonoBehaviour
{
    [SerializeField] private IngredientDefinition[] ingredients =
    {
        new IngredientDefinition("rum", "Ром", true, 0, 0, 3, 0),
        new IngredientDefinition("lime", "Лайм", false, 0, 2, 0, 1),
        new IngredientDefinition("sugar", "Сахар", false, 2, 0, 0, 0),
        new IngredientDefinition("mint", "Мята", false, 0, 0, 0, 2),
        new IngredientDefinition("soda", "Содовая", true, 0, 0, 0, 1),
        new IngredientDefinition("strawberry", "Клубника", false, 2, 1, 0, 0)
    };

    public IngredientDefinition Find(string id)
    {
        return Array.Find(ingredients, ingredient => ingredient.id == id);
    }
}
