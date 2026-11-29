using System;
using System.Collections.Generic;

public class CoalMine : Production
{
    public CoalMine(string name, List<byte> recipeList, byte activeRecipe, double efficiency) : base(name, recipeList, activeRecipe, efficiency)
    {

    }
}
