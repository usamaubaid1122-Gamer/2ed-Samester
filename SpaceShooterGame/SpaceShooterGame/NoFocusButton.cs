using System.Windows.Forms;

namespace SpaceShooterGame
{
    // A normal Button that can never get keyboard focus.
    // Because of this, the arrow keys and Space keep working
    // on the form even after the player clicks the button.
    public class NoFocusButton : Button
    {
        public NoFocusButton()
        {
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
        }
    }
}
