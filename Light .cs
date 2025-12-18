using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр2
{
    internal class Light : GameObject, ITriggerable
    {
        private bool IsOn = true;
        public Light(int id, string name, bool isActive) : base(id, name, isActive)
        {
        }

        public void Trigger()
        {
            if (IsOn == true)
            {
                IsOn = false;
            }
            else
            {
                IsOn = false;
            }
        }
    }
}
