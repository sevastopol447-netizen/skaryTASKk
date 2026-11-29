using System;
using System.Collections.Generic;
public class Powerplant : Production
{
    public Powerplant(string name, List<byte> recipeList, byte activeRecipe, double efficiency) : base(name, recipeList, activeRecipe, efficiency)
    {
        
    }
}
