using System.Drawing;
using System.Windows.Forms;

namespace SpaceShooterGame
{

    public abstract class GameObject
    {
        protected PictureBox box;

        protected GameObject(Image image, int width, int height, int x, int y)
        {
            box = new PictureBox();
            box.Image = image;
            box.SizeMode = PictureBoxSizeMode.StretchImage;
            box.BackColor = Color.Transparent;
            box.Size = new Size(width, height);
            box.Location = new Point(x, y);
        }

        public int Left { get { return box.Left; } }
        public int Top { get { return box.Top; } }
        public int Right { get { return box.Right; } }
        public int Bottom { get { return box.Bottom; } }
        public int Width { get { return box.Width; } }
        public int Height { get { return box.Height; } }

        public virtual Rectangle HitBox
        {
            get { return box.Bounds; }
        }

        public void AddTo(Control parent)
        {
            parent.Controls.Add(box);
        }

        public void Destroy()
        {
            if (box.Parent != null)
            {
                box.Parent.Controls.Remove(box);
            }
            box.Dispose();
        }
    }
}
