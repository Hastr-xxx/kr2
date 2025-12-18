using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр2
{
    internal class Trap : GameObject, IInteractable, IDamageable
    {
        private int Damage;
        public Trap(int id, string name, bool isActive, int Damage) : base(id, name, isActive)
        {
            this.Damage = Damage;
        }

        public void ApplyDamage(int amount)
        {
            Disable();
        }

        public void Interact(Player player)
        {
            player.ApplayDamage(Damage);
            Console.WriteLine($"Нанесен урон {Damage}");
            Console.WriteLine($"Текущее здоровье {player.HP}");
        }

        public override string Info()
        {
            return $"Айди объекта:= {Id}, имя оъекта:= {Name}, Я ловушка";
        }
    }
}
