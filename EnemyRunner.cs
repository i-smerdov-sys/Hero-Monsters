using System;
using System.Drawing;

namespace HeroAndMonsters
{
    public class EnemyRunner : EnemyBase
    {
        int dashTimer = 0;
        int restTimer = 0;
        bool dashing = false;

        public EnemyRunner(int x, int y) : base(x, y)
        {
            Speed = 6;
        }

        public override void Update(Player player)
        {
            if (dashing)
            {
                dashTimer--;

                MoveTowards(player);

                if (dashTimer <= 0)
                {
                    dashing = false;
                    restTimer = 25;
                }
            }
            else
            {
                restTimer--;

                if (restTimer <= 0)
                {
                    dashing = true;
                    dashTimer = 10;
                }
            }
        }

        void MoveTowards(Player player)
        {
            if (player.X > X) X += Speed;
            if (player.X < X) X -= Speed;

            if (player.Y > Y) Y += Speed;
            if (player.Y < Y) Y -= Speed;
        }

        public override void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.OrangeRed, X, Y, 28, 28);
        }
    }
}