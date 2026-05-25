using System;
using System.Drawing;

namespace HeroAndMonsters
{
    public class EnemyShooter : EnemyBase
    {
        int shootTimer = 60;

        public static Action<int, int, int, int> ShootEvent;

        public EnemyShooter(int x, int y) : base(x, y)
        {
            Speed = 1;
        }

        public override void Update(Player player)
        {
            base.Update(player);

            shootTimer--;

            if (shootTimer <= 0)
            {
                shootTimer = 90;

                ShootEvent?.Invoke(X, Y, player.X, player.Y);
            }
        }

        public override void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.Blue, X, Y, 30, 30);
        }
    }
}