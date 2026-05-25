using System;
using System.Collections.Generic;
using System.Drawing;

namespace HeroAndMonsters
{
    public class Boss
    {
        public int X, Y;

        public int hp = 200;
        public int maxHp = 200;

        int shootTimer = 0;
        int burstTimer = 0;

        List<Bullet> bullets;
        Random rand;

        public Boss(int x, int y, List<Bullet> bullets, Random rand)
        {
            X = x;
            Y = y;

            this.bullets = bullets;
            this.rand = rand;
        }

        public void Update(Player player)
        {
            shootTimer++;
            burstTimer++;

            //СТРЕЛЬБА В ИГРОКА
            if (shootTimer >= 25)
            {
                shootTimer = 0;

                bullets.Add(new Bullet(
                    X + 60,
                    Y + 60,
                    player.X,
                    player.Y
                ));
            }

            //ПУЛИ ВО ВСЕ СТОРОНЫ
            if (burstTimer >= 120)
            {
                burstTimer = 0;

                int bulletCount = 16;

                for (int i = 0; i < bulletCount; i++)
                {
                    double angle = i * (Math.PI * 2 / bulletCount);

                    int targetX =
                        X + 60 + (int)(Math.Cos(angle) * 500);

                    int targetY =
                        Y + 60 + (int)(Math.Sin(angle) * 500);

                    bullets.Add(new Bullet(
                        X + 60,
                        Y + 60,
                        targetX,
                        targetY
                    ));
                }
            }
        }

        public void TakeDamage(int dmg)
        {
            hp -= dmg;
        }

        public bool IsDead()
        {
            return hp <= 0;
        }

        public Rectangle Hitbox()
        {
            return new Rectangle(X, Y, 120, 120);
        }

        public void Draw(Graphics g)
        {
            //ТЕЛО БОССА
            g.FillEllipse(
                Brushes.DarkRed,
                X,
                Y,
                120,
                120
            );

            //ТЕКСТ
            g.DrawString(
                "BOSS",
                new Font("Arial", 16, FontStyle.Bold),
                Brushes.White,
                X + 28,
                Y - 28
            );

            //HP BAR
            int barWidth = 120;

            int hpWidth =
                (int)((hp / (float)maxHp) * barWidth);

            g.FillRectangle(
                Brushes.Black,
                X,
                Y - 20,
                barWidth,
                12
            );

            g.FillRectangle(
                Brushes.Red,
                X,
                Y - 20,
                hpWidth,
                12
            );

            g.DrawRectangle(
                Pens.White,
                X,
                Y - 20,
                barWidth,
                12
            );
        }
    }
}