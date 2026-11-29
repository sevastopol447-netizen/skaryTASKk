using System;

public enum ResourceTypes
{
    electricity = 1,
    ore = 2,
    coal = 3,
    oil = 4,
    iron = 5,
    copper = 6,
    lead = 7,
    fuel = 8,
    plastic = 9,
    kettle =10
}


public class Resource
{
    public int id;
    public int autoink = 1;
    public string name;
    public int price;
    public ResourceTypes type;

    public Resource(string name, int price, ResourceTypes type)
    {
        id = autoink++;
        this.name = name;
        this.price = price;
        this.type = type;
    }
}
