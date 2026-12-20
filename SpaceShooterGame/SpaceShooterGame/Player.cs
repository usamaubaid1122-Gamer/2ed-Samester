using System;
using System.Drawing;

namespace SpaceShooterGame
{

    public class Player : GameObject
    {
        public const int ShipWidth = 64;
        public const int ShipHeight = 64;

        private int speed = 8;  

        public Player(Image image, int x, int y)
            : base(image, ShipWidth, ShipHeight, x, y)
        {
        }

        public override Rectangle HitBox
        {
            get { return Rectangle.Inflate(box.Bounds, -12, -12); }
        }

        public void Move(int dx, int dy, Rectangle area)
        {
            int newLeft = box.Left + dx * speed;
            int newTop = box.Top + dy * speed;

            newLeft = Math.Max(area.Left, Math.Min(area.Right - box.Width, newLeft));
            newTop = Math.Max(area.Top, Math.Min(area.Bottom - box.Height, newTop));

            box.Location = new Point(newLeft, newTop);
        }


        public void Reset(int x, int y)
        {
            box.Location = new Point(x, y);
            box.Visible = true;
        }

        public void Hide()
        {
            box.Visible = false;
        }
    }
}
