using System;
using System.Drawing;
using static System.Windows.Forms.AxHost;

namespace HeroAndMonsters
{
    public class Bullet
    {
        public int X, Y;
        int dx, dy;
        int speed = 6;
        int hp = 1;
        int damageCooldown = 0;

        public Bullet(int x, int y, int tx, int ty)
        {
            X = x;
            Y = y;

            int dirX = tx - x;
            int dirY = ty - y;

            double len = Math.Sqrt(dirX * dirX + dirY * dirY);

            dx = (int)(dirX / len * speed);
            dy = (int)(dirY / len * speed);
        }

        public void Update()
        {
            X += dx;
            Y += dy;
        }

        public void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.Yellow, X, Y, 8, 8);
        }

        public bool Hit(Player p)
        {
            return new Rectangle(X, Y, 8, 8).IntersectsWith(p.Hitbox());
        }

        public bool OffScreen()
        {
            return X < 0 || X > 1000 || Y < 0 || Y > 700;
        }

        public Rectangle Hitbox()
        {
            return new Rectangle((int)X, (int)Y, 10, 10);
        }
    }

}