using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр2
{
    internal abstract class GameObject
    {
        protected int Id;
        protected string Name;
        protected bool IsActive = true;

        public GameObject(int id, string name, bool isActive)
        {
            this.Id = id;
            this.Name = name;
            this.IsActive = isActive;
        }

        public int ID
        {
            get { return Id; } 
        }

        public string NAME
        {
            get { return Name; } 
        }

        public bool ISACTIVE
        {
            get { return IsActive; }    
        }

        public void Enable()
        {
            IsActive = true;
        }

        public void Disable()
        {
            IsActive = false;
        }

        public virtual string Info()
        {
            return $"Айди объекта:= {Id}, имя оъекта:= {Name}";
        }
    }
}
