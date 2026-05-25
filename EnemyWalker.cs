using System.Drawing;

namespace HeroAndMonsters
{
    public class EnemyWalker : EnemyBase
    {
        public EnemyWalker(int x, int y) : base(x, y) { }

        public override void Update(Player player)
        {
            if (player.X > X) X++;
            if (player.X < X) X--;

            if (player.Y > Y) Y++;
            if (player.Y < Y) Y--;
        }

        public override void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.Red, X, Y, 25, 25);
        }
    }
}