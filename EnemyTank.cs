using System.Drawing;

namespace HeroAndMonsters
{
    public class EnemyTank : EnemyBase
    {
        public int hp = 2;

        public EnemyTank(int x, int y) : base(x, y)
        {
            Speed = 1;
        }

        public bool Damage(Player player)
        {
            player.TakeDamage(1);
            return hp <= 0;
        }

        public override void Draw(Graphics g)
        {
            g.FillRectangle(
                Brushes.DarkRed,
                X,
                Y,
                45,
                45);
        }
    }
}