using System.Drawing;

namespace HeroAndMonsters
{
    public class Coin
    {
        public int X, Y;

        public Coin(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.Gold, X, Y, 15, 15);
        }

        public Rectangle Hitbox()
        {
            return new Rectangle(X, Y, 15, 15);
        }

        public bool Hit(Player p)
        {
            return Hitbox().IntersectsWith(p.Hitbox());
        }
    }
}