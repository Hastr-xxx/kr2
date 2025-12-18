using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace кр2
{
    internal class Scene
    {
        protected List<GameObject> Objects;

        public void PrintAll()
        {
            foreach (GameObject obj in Objects)
            {
                Console.WriteLine(obj.Info());
            }
        }

        public Scene()
        {
            Objects = new List<GameObject>();
        }

        public List<GameObject> OBJECTS
        { get { return Objects; } }


        public void AddObject(GameObject obj)
        {
            Objects.Add(obj);
        }
    }
}
