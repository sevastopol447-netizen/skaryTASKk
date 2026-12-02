using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace skaryTaskk.Entities.Resource_Managment
{
    internal class Warehouse
    {
        public readonly int id;
        private static int autoink = 1;
        private List<Resource> resourceList;

        public Warehouse()
        {
            id = autoink++;
            resourceList = new List<Resource>();
        }
        public void AddResource(Resource resource)
        {
            resourceList.Add(resource);
        }
        public void RemoveResource(Resource resource)
        {
            resourceList.Remove(resource);
        }
        public void AddManyOfResourse(Resource resource, int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                AddResource(resource);
            }
        }
        public void RemoveManyOfResourse(Resource resource, int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                RemoveResource(resource);
            }
        }
    }
}
