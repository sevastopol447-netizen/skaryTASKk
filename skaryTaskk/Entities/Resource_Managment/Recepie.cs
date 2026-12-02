using System;
using System.Collections.Generic;

namespace skaryTaskk.Entities.Resource_Managment
{
    internal class Recepie
    {
        public int id;
        public int autoink = 1;
        public string name;
        public Dictionary<Resource, int> requiredResourcesList;
        public Dictionary<Resource, int> receivedResourcesList;
        public int duration;

        public Recepie(string name, int duration)
        {
            id = autoink++;
            this.name = name;
            this.duration = duration;
            requiredResourcesList = receivedResourcesList = new Dictionary<Resource, int>();
        }

        public void AddIngredient(Resource resource, int amount)
        {
            requiredResourcesList.Add(resource, amount);
        }

        public void AddOutput(Resource resource, int amount)
        {
            receivedResourcesList.Add(resource, amount);
        }

        public Dictionary<Resource, int> GetRecepieIngredients()
        {
            return requiredResourcesList;
        }

        public Dictionary<Resource, int> GetRecepieOutput()
        {
            return receivedResourcesList;
        }
    }
}
