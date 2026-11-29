using System;
using System.Collections.Generic;
public class OilRig : Production
{
    public OilRig(string name, List<byte> recipeList, byte activeRecipe, double efficiency) : base(name, recipeList, activeRecipe, efficiency)
    {

    }
}
