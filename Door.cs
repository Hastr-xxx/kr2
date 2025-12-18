using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр2
{
    internal class Door : GameObject, IInteractable
    {
        private string requiredAccess = "Access denied";

        public Door(int id, string name, bool isActive) : base(id, name, isActive)
        {
        }

        public void Interact(Player player)
        {
            if (player.HASACCESSCARD == true)
            {
                requiredAccess = "Door opened";
            }
            else
            {
                requiredAccess = "Access denied";
            }
            Console.WriteLine(requiredAccess);
        }

        public override string Info()
        {
            return $"Айди объекта:= {Id}, имя оъекта:= {Name}, Я дверь, я дверь, я дверь";
        }
    }
}
