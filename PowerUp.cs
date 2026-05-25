using System.Drawing;

namespace HeroAndMonsters
{
    public class PowerUp
    {
        public int X;
        public int Y;
        public int Type;

        public PowerUp(int x, int y, int type)
        {
            X = x;
            Y = y;
            Type = type;
        }

        public Rectangle Hitbox()
        {
            return new Rectangle(X, Y, 20, 20);
        }

        public bool Hit(Player player)
        {
            return Hitbox().IntersectsWith(player.Hitbox());
        }

        public void Draw(Graphics g)
        {
            Brush brush;

            switch (Type)
            {
                case 0: brush = Brushes.Green; break; 
                case 1: brush = Brushes.Blue; break;   
                case 2: brush = Brushes.Yellow; break; 
                default: brush = Brushes.White; break;
            }

            g.FillEllipse(brush, X, Y, 20, 20);
        }
    }
}