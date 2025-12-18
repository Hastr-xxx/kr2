using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр2
{
    internal class Button : GameObject, IInteractable
    {
        ITriggerable target;
        public Button(int id, string name, bool isActive) : base(id, name, isActive)
        {
        }

        public void Interact(Player player)
        {
            target.Trigger();
        }
    }
}
