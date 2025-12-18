using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр2
{
    internal class Player
    {
        protected int Hp;
        protected bool HasAccessCard;
        protected int LastCheckpointId;

        public Player(int hp, bool hasAccessCard, int lastCheckpointId  )
        {
            Hp = hp;
            HasAccessCard = hasAccessCard;
            LastCheckpointId = lastCheckpointId;
        }

        public int HP
        {
            get { return Hp; } 
        }

        public bool HASACCESSCARD
        { 
            get { return HasAccessCard; }
        }

        public int LASTCHECKPOINT
        {
            get { return LastCheckpointId; }
        }

        public void ChangeCheckPoint(int ID)
        {
            LastCheckpointId = ID;
        }

        public void ApplayDamage(int damage)
        {
            Hp -= damage;
        }
    }
}
