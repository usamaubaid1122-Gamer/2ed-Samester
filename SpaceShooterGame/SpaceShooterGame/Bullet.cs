using System.Drawing;

namespace SpaceShooterGame
{
    public class Bullet : GameObject
    {
        public const int BulletWidth = 10;
        public const int BulletHeight = 28;

        private int speed = 14;

        public Bullet(Image image, int x, int y)
            : base(image, BulletWidth, BulletHeight, x, y)
        {
        }

        public void Move()
        {
            box.Top -= speed;
        }

        public bool IsAbove(int topLimit)
        {
            return box.Bottom < topLimit;
        }
    }
}
