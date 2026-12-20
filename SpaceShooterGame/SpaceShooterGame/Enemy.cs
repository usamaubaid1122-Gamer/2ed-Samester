using System.Drawing;

namespace SpaceShooterGame
{
    public class Enemy : GameObject
    {
        public const int ShipWidth = 56;
        public const int ShipHeight = 56;

        private int speed;

        public Enemy(Image image, int x, int y, int speed)
            : base(image, ShipWidth, ShipHeight, x, y)
        {
            this.speed = speed;
        }

        public override Rectangle HitBox
        {
            get { return Rectangle.Inflate(box.Bounds, -8, -8); }
        }

        public void Move()
        {
            box.Top += speed;
        }

        public bool IsBelow(int bottomLimit)
        {
            return box.Top > bottomLimit;
        }
    }
}
