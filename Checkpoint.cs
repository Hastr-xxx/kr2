using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр2
{
    internal class Checkpoint : GameObject, IInteractable
    {
        public Checkpoint(int id, string name, bool isActive) : base(id, name, isActive)
        {
        }

        public void Interact(Player player)
        {
            player.ChangeCheckPoint(Id);
            Console.WriteLine($"Текущее сохранение: {Id}");
        }

        public override string Info()
        {
            return $"Айди объекта:= {Id}, имя оъекта:= {Name}, Я сохранение";
        }
    }
}
