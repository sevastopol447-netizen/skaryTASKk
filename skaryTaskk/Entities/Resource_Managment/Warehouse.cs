using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace skaryTaskk.Entities.Resource_Managment
{
    internal class Warehouse
    {
        public int id;
        public int autoink = 1;
        public List<Resource> resourceList;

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
    }
}
