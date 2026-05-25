using System.Drawing;

namespace HeroAndMonsters
{
    public class Player
    {
        public int X;
        public int Y;

        public int hp = 5;
        public int maxHp = 5;

        public float Speed = 5f;
        public int BaseSpeed = 5;

        public Player(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Move(bool left, bool right, bool up, bool down)
        {
            if (left) X -= (int)Speed;
            if (right) X += (int)Speed;
            if (up) Y -= (int)Speed;
            if (down) Y += (int)Speed;
        }

        public void TakeDamage(int dmg)
        {
            hp -= dmg;

            if (hp < 0)
                hp = 0;
        }

        public bool IsDead()
        {
            return hp <= 0;
        }

        public void Heal(int value)
        {
            hp += value;

            if (hp > maxHp)
                hp = maxHp;
        }

        public void ResetSpeed()
        {
            Speed = BaseSpeed;
        }

        public Rectangle Hitbox()
        {
            return new Rectangle(X, Y, 30, 30);
        }

        public void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.Cyan, X, Y, 30, 30);

            g.FillRectangle(Brushes.Black, X, Y - 10, 30, 5);
        }
    }
}