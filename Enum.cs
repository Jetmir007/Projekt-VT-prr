using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projekt_VT_prr
{
    public class Enum
    {
        public enum Gamestate
        {
            Menu,
            Playing,
            Leveldone,
            GameOver
        }

        public enum Playertype
        {
            Cube,
            Wave,
            Ship
        }

        public enum Obstacle
        {
            Block,
            Spike
        }
    }
}
