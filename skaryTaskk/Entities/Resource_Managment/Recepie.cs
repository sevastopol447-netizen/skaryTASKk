using System;
using System.Collections.Generic;

namespace skaryTaskk.Entities.Resource_Managment
{
    internal class Recepie
    {
        public readonly int id;
        private static int autoink = 1;
        private string name;
        private Dictionary<Resource, int> requiredResourcesList;
        private Dictionary<Resource, int> receivedResourcesList;
        private int duration;

        public Recepie(string name, int duration)
        {
            id = autoink++;
            this.name = name;
            this.duration = duration;
            requiredResourcesList = new Dictionary<Resource, int>();
            receivedResourcesList = new Dictionary<Resource, int>();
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
