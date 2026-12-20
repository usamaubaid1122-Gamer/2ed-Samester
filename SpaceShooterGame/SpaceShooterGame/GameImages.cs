using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SpaceShooterGame
{
    public class GameImages
    {
        public Image Player { get; private set; }
        public Image Enemy { get; private set; }
        public Image Bullet { get; private set; }
        public Image Background { get; private set; }

        public GameImages()
        {
            string folder = Path.Combine(Application.StartupPath, "Images");

            Player = LoadImage(folder, "player.png");
            Enemy = LoadImage(folder, "enemy.png");
            Bullet = LoadImage(folder, "bullet.png");
            Background = LoadImage(folder, "background.png");
        }

        private static Image LoadImage(string folder, string fileName)
        {
            string path = Path.Combine(folder, fileName);

            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Image not found:\n" + path);
            }

            using (Image temp = Image.FromFile(path))
            {
                return new Bitmap(temp);
            }
        }
    }
}
