using System;
using System.Drawing;

namespace HeroAndMonsters
{
    public class Sword
    {
        Player player;

        public int Length = 70;

        public int count = 1;
        public int power = 1;

        float angle = 0;

        bool attacking = false;

        int attackTimer = 0;
        int cooldown = 0;

        public Sword(Player p)
        {
            player = p;
        }

        public void AddSword()
        {
            if (count < 4)
            {
                count++;
                Length += 8;
                power++;
            }
        }

        public void Update(bool attack)
        {
            if (cooldown > 0)
                cooldown--;

            if (attack && !attacking && cooldown <= 0)
            {
                attacking = true;
                attackTimer = 40;
                angle = 0;
            }

            if (attacking)
            {
                angle += 18f;

                attackTimer--;

                if (attackTimer <= 0)
                {
                    attacking = false;
                    cooldown = 60;
                }
            }
        }

        //ENEMIES
        public bool Hit(EnemyBase enemy)
        {
            if (!attacking)
                return false;

            Point center = new Point(player.X + 15, player.Y + 15);

            for (int i = 0; i < count; i++)
            {
                float a = angle + (360f / count) * i;
                double rad = a * Math.PI / 180;

                int sx = center.X + (int)(Math.Cos(rad) * Length);
                int sy = center.Y + (int)(Math.Sin(rad) * Length);

                Rectangle hitbox = new Rectangle(sx - 15, sy - 15, 30, 30);

                if (hitbox.IntersectsWith(enemy.Hitbox()))
                    return true;
            }

            return false;
        }

        //BOSS
        public bool Hit(Boss boss)
        {
            if (!attacking)
                return false;

            Point center = new Point(player.X + 15, player.Y + 15);

            for (int i = 0; i < count; i++)
            {
                float a = angle + (360f / count) * i;
                double rad = a * Math.PI / 180;

                int sx = center.X + (int)(Math.Cos(rad) * Length);
                int sy = center.Y + (int)(Math.Sin(rad) * Length);

                Rectangle hitbox = new Rectangle(sx - 15, sy - 15, 30, 30);

                if (hitbox.IntersectsWith(boss.Hitbox()))
                    return true;
            }

            return false;
        }

        public Rectangle Hitbox()
        {
            return new Rectangle(player.X - 20, player.Y - 20, 90, 90);
        }

        public void Draw(Graphics g)
        {
            if (!attacking)
                return;

            Point center = new Point(player.X + 15, player.Y + 15);

            for (int i = 0; i < count; i++)
            {
                float a = angle + (360f / count) * i;
                double rad = a * Math.PI / 180;

                int sx = center.X + (int)(Math.Cos(rad) * Length);
                int sy = center.Y + (int)(Math.Sin(rad) * Length);

                using (Pen pen = new Pen(Color.Silver, 10))
                {
                    g.DrawLine(pen, center.X, center.Y, sx, sy);
                }
            }
        }
    }
}