using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpaceShooterGame
{
    // THE SCREEN. Form1 only shows things (labels, buttons, messages)
    // and passes key presses to the Game class. The rules live in Game.cs.
    public partial class Form1 : Form
    {
        // ---------- Layout (the form is 800 x 690) ----------
        private const int HudHeight = 40;      // top bar: level, kills, score
        private const int BottomHeight = 50;   // bottom bar: bullet buttons

        // ---------- Colour palette (same colours everywhere) ----------
        private readonly Color panelColor = Color.FromArgb(12, 16, 38);
        private readonly Color accentColor = Color.FromArgb(0, 200, 255);   // cyan
        private readonly Color amberColor = Color.FromArgb(255, 200, 80);   // yellow-orange
        private readonly Color textColor = Color.FromArgb(225, 235, 255);
        private readonly Color dimButtonColor = Color.FromArgb(30, 40, 72);
        private readonly Color dangerColor = Color.FromArgb(255, 75, 100);  // red
        private readonly Color winColor = Color.FromArgb(90, 235, 150);     // green

        // ---------- Game ----------
        private GameImages images;
        private Game game;
        private GameState shownState;   // the state the message panel is currently showing

        // ---------- Controls ----------
        private Panel hudPanel, bottomPanel, messagePanel;
        private Label lblLevel, lblKills, lblScore, lblMode, lblHint;
        private Label lblTitle, lblSub;
        private NoFocusButton btnSingle, btnDouble, btnRestart;

        public Form1()
        {
            InitializeComponent();

            images = new GameImages();                 // load the 4 pictures
            BackgroundImage = images.Background;

            BuildHud();
            BuildBottomBar();
            BuildMessagePanel();

            // The play area is the space between the top bar and the bottom bar.
            Rectangle playArea = new Rectangle(0, HudHeight, ClientSize.Width,
                                               ClientSize.Height - HudHeight - BottomHeight);
            game = new Game(this, images, playArea);

            UpdateModeButtons();
            RefreshScreen();
            shownState = game.State;

            gameTimer.Start();
        }

        // Reduces flicker when many PictureBoxes move at the same time.
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;   // WS_EX_COMPOSITED
                return cp;
            }
        }

        // Stops Windows from using the arrow keys to move between controls,
        // so the arrow keys reach our KeyDown event.
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Left || keyData == Keys.Right ||
                keyData == Keys.Up || keyData == Keys.Down)
            {
                return false;
            }
            return base.ProcessDialogKey(keyData);
        }

        // =====================================================
        //  Building the screen
        // =====================================================

        // Top bar: Level | Kills | Score
        private void BuildHud()
        {
            hudPanel = new Panel();
            hudPanel.BackColor = panelColor;
            hudPanel.SetBounds(0, 0, ClientSize.Width, HudHeight);

            lblLevel = MakeLabel(15, 0, 260, HudHeight, 13, amberColor, ContentAlignment.MiddleLeft);
            lblKills = MakeLabel(290, 0, 220, HudHeight, 13, accentColor, ContentAlignment.MiddleCenter);
            lblScore = MakeLabel(525, 0, 260, HudHeight, 13, textColor, ContentAlignment.MiddleRight);

            hudPanel.Controls.Add(lblLevel);
            hudPanel.Controls.Add(lblKills);
            hudPanel.Controls.Add(lblScore);
            Controls.Add(hudPanel);
        }

        // Bottom bar: Single / Double buttons, selected mode, key hints
        private void BuildBottomBar()
        {
            bottomPanel = new Panel();
            bottomPanel.BackColor = panelColor;
            bottomPanel.SetBounds(0, ClientSize.Height - BottomHeight, ClientSize.Width, BottomHeight);

            btnSingle = MakeButton("Single Bullet", 15, 8, 140, 34);
            btnSingle.Click += btnSingle_Click;

            btnDouble = MakeButton("Double Bullet", 165, 8, 140, 34);
            btnDouble.Click += btnDouble_Click;

            lblMode = MakeLabel(318, 0, 160, BottomHeight, 10, accentColor, ContentAlignment.MiddleLeft);

            lblHint = MakeLabel(480, 0, 305, BottomHeight, 9, textColor, ContentAlignment.MiddleRight);
            lblHint.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblHint.Text = "Move: Arrows   Fire: Space   Restart: Enter";

            bottomPanel.Controls.Add(btnSingle);
            bottomPanel.Controls.Add(btnDouble);
            bottomPanel.Controls.Add(lblMode);
            bottomPanel.Controls.Add(lblHint);
            Controls.Add(bottomPanel);
        }

        // The box in the middle of the screen: "Level Complete", "Game Over", "You Win"
        private void BuildMessagePanel()
        {
            int panelW = 440;
            int panelH = 220;

            messagePanel = new Panel();
            messagePanel.BackColor = panelColor;
            messagePanel.SetBounds((ClientSize.Width - panelW) / 2,
                                   HudHeight + (ClientSize.Height - HudHeight - BottomHeight - panelH) / 2,
                                   panelW, panelH);
            messagePanel.Visible = false;

            lblTitle = MakeLabel(0, 25, panelW, 60, 26, textColor, ContentAlignment.MiddleCenter);
            lblSub = MakeLabel(0, 90, panelW, 50, 11, textColor, ContentAlignment.MiddleCenter);
            lblSub.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

            btnRestart = MakeButton("Restart", (panelW - 160) / 2, 150, 160, 42);
            btnRestart.Click += btnRestart_Click;

            messagePanel.Controls.Add(lblTitle);
            messagePanel.Controls.Add(lblSub);
            messagePanel.Controls.Add(btnRestart);
            Controls.Add(messagePanel);
        }

        // Helper: make a label with the settings we always use.
        private Label MakeLabel(int x, int y, int w, int h, float size, Color color, ContentAlignment align)
        {
            Label label = new Label();
            label.AutoSize = false;
            label.SetBounds(x, y, w, h);
            label.Font = new Font("Segoe UI", size, FontStyle.Bold);
            label.ForeColor = color;
            label.BackColor = Color.Transparent;
            label.TextAlign = align;
            return label;
        }

        // Helper: make a flat button that cannot take keyboard focus.
        private NoFocusButton MakeButton(string text, int x, int y, int w, int h)
        {
            NoFocusButton button = new NoFocusButton();
            button.Text = text;
            button.SetBounds(x, y, w, h);
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = accentColor;
            button.FlatAppearance.BorderSize = 1;
            button.Cursor = Cursors.Hand;
            return button;
        }

        // =====================================================
        //  Updating the screen
        // =====================================================

        // The selected button is bright cyan, the other one is dark.
        private void UpdateModeButtons()
        {
            bool single = (game.BulletMode == BulletMode.Single);

            btnSingle.BackColor = single ? accentColor : dimButtonColor;
            btnSingle.ForeColor = single ? panelColor : textColor;
            btnDouble.BackColor = single ? dimButtonColor : accentColor;
            btnDouble.ForeColor = single ? textColor : panelColor;

            lblMode.Text = "Mode: " + (single ? "Single" : "Double");
        }

        // Updates the top bar and the message box from the Game data.
        private void RefreshScreen()
        {
            lblLevel.Text = "Level " + game.LevelNumber + " - " + game.LevelName;
            lblKills.Text = "Kills: " + game.Kills + " / " + game.KillTarget;
            lblScore.Text = "Score: " + game.Score;

            // Only change the message box when the game state changes.
            if (game.State != shownState)
            {
                shownState = game.State;
                ShowMessageForState();
            }
        }

        private void ShowMessageForState()
        {
            switch (game.State)
            {
                case GameState.Playing:
                    messagePanel.Visible = false;
                    break;

                case GameState.LevelComplete:
                    lblTitle.Text = "LEVEL " + game.LevelNumber + " COMPLETE!";
                    lblTitle.ForeColor = amberColor;
                    lblSub.Text = "Get ready for Level " + game.NextLevelNumber +
                                  " (" + game.NextLevelName + ")";
                    btnRestart.Visible = false;
                    messagePanel.Visible = true;
                    break;

                case GameState.GameOver:
                    lblTitle.Text = "GAME OVER";
                    lblTitle.ForeColor = dangerColor;
                    lblSub.Text = "Your score: " + game.Score + "\nPress Enter or click Restart";
                    btnRestart.Visible = true;
                    btnRestart.BackColor = dangerColor;
                    btnRestart.ForeColor = panelColor;
                    messagePanel.Visible = true;
                    break;

                case GameState.Won:
                    lblTitle.Text = "YOU WIN!";
                    lblTitle.ForeColor = winColor;
                    lblSub.Text = "All 3 levels completed! Score: " + game.Score +
                                  "\nPress Enter or click Restart";
                    btnRestart.Visible = true;
                    btnRestart.BackColor = winColor;
                    btnRestart.ForeColor = panelColor;
                    messagePanel.Visible = true;
                    break;
            }
        }

        // =====================================================
        //  Events
        // =====================================================

        // Timer: runs the game ~50 times per second.
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            game.Update();
            RefreshScreen();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left: game.MoveLeft = true; break;
                case Keys.Right: game.MoveRight = true; break;
                case Keys.Up: game.MoveUp = true; break;
                case Keys.Down: game.MoveDown = true; break;
                case Keys.Space: game.FireHeld = true; break;

                case Keys.Enter:
                    // Enter restarts only when the game is finished.
                    if (game.State == GameState.GameOver || game.State == GameState.Won)
                    {
                        game.Restart();
                    }
                    break;
            }
            e.Handled = true;
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left: game.MoveLeft = false; break;
                case Keys.Right: game.MoveRight = false; break;
                case Keys.Up: game.MoveUp = false; break;
                case Keys.Down: game.MoveDown = false; break;
                case Keys.Space: game.FireHeld = false; break;
            }
            e.Handled = true;
        }

        // If the player switches to another window, release all keys.
        private void Form1_Deactivate(object sender, EventArgs e)
        {
            if (game != null) game.ReleaseKeys();
        }

        private void btnSingle_Click(object sender, EventArgs e)
        {
            game.BulletMode = BulletMode.Single;
            UpdateModeButtons();
        }

        private void btnDouble_Click(object sender, EventArgs e)
        {
            game.BulletMode = BulletMode.Double;
            UpdateModeButtons();
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            game.Restart();
        }
    }
}
