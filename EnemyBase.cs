using System.Drawing;

namespace HeroAndMonsters
{
    public class EnemyBase
    {
        public int X;
        public int Y;
        public int Speed = 2;

        public EnemyBase(int x, int y)
        {
            X = x;
            Y = y;
        }

        public virtual void Update(Player player)
        {
            if (player.X > X) X += Speed;
            if (player.X < X) X -= Speed;

            if (player.Y > Y) Y += Speed;
            if (player.Y < Y) Y -= Speed;
        }

        public virtual void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.Red, X, Y, 30, 30);
        }

        public Rectangle Hitbox()
        {
            return new Rectangle(X, Y, 30, 30);
        }

        public bool Hit(Player player)
        {
            return Hitbox().IntersectsWith(player.Hitbox());
        }
    }
}