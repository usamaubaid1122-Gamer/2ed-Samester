using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SpaceShooterGame
{
    public class Game
    {
        private const int FireDelay = 10;         
        private const int PointsPerKill = 10;
        private const int LevelPauseTicks = 100;  

        private readonly Control container;       
        private readonly GameImages images;
        private readonly Rectangle playArea;     
        private readonly Random random = new Random();
        private readonly LevelInfo[] levels;

        private Player player;
        private readonly List<Enemy> enemies = new List<Enemy>();
        private readonly List<Bullet> bullets = new List<Bullet>();

        private int levelIndex;   
        private int kills;           
        private int score;
        private int fireCooldown;
        private int spawnCooldown;
        private int pauseCounter;
        private GameState state;

        public bool MoveLeft { get; set; }
        public bool MoveRight { get; set; }
        public bool MoveUp { get; set; }
        public bool MoveDown { get; set; }
        public bool FireHeld { get; set; }

        public BulletMode BulletMode { get; set; }

        public GameState State { get { return state; } }
        public int Score { get { return score; } }
        public int Kills { get { return kills; } }
        public int LevelNumber { get { return levels[levelIndex].Number; } }
        public string LevelName { get { return levels[levelIndex].Name; } }
        public int KillTarget { get { return levels[levelIndex].KillTarget; } }
        public int NextLevelNumber { get { return levels[levelIndex].Number + 1; } }
        public string NextLevelName
        {
            get { return levelIndex + 1 < levels.Length ? levels[levelIndex + 1].Name : ""; }
        }

        public Game(Control container, GameImages images, Rectangle playArea)
        {
            this.container = container;
            this.images = images;
            this.playArea = playArea;
            this.BulletMode = BulletMode.Single;

            levels = new LevelInfo[]
            {
                new LevelInfo(1, "Easy",   5,  3, 2, 60),
                new LevelInfo(2, "Medium", 10, 5, 3, 45),
                new LevelInfo(3, "Hard",   15, 6, 5, 30)
            };

            player = new Player(images.Player, 0, 0);
            player.AddTo(container);

            Restart();
        }

        public void Restart()
        {
            score = 0;
            StartLevel(0);
        }

        private void StartLevel(int index)
        {
            levelIndex = index;
            kills = 0;
            fireCooldown = 0;
            spawnCooldown = 0;
            ClearObjects();

            int x = playArea.Left + (playArea.Width - Player.ShipWidth) / 2;
            int y = playArea.Bottom - Player.ShipHeight - 10;
            player.Reset(x, y);

            state = GameState.Playing;
        }

        private void ClearObjects()
        {
            foreach (Enemy enemy in enemies) enemy.Destroy();
            foreach (Bullet bullet in bullets) bullet.Destroy();
            enemies.Clear();
            bullets.Clear();
        }

        public void ReleaseKeys()
        {
            MoveLeft = false;
            MoveRight = false;
            MoveUp = false;
            MoveDown = false;
            FireHeld = false;
        }

        public void Update()
        {
            if (state == GameState.Playing)
            {
                UpdatePlaying();
            }
            else if (state == GameState.LevelComplete)
            {
                pauseCounter--;
                if (pauseCounter <= 0)
                {
                    StartLevel(levelIndex + 1);
                }
            }
        }

        private void UpdatePlaying()
        {
            MovePlayer();
            HandleFiring();
            MoveBullets();
            SpawnEnemies();
            MoveEnemies();
            CheckBulletHitsEnemy();

            if (state != GameState.Playing) return;

            CheckEnemyHitsPlayer();
        }

        private void MovePlayer()
        {
            int dx = 0;
            int dy = 0;
            if (MoveLeft) dx -= 1;
            if (MoveRight) dx += 1;
            if (MoveUp) dy -= 1;
            if (MoveDown) dy += 1;

            player.Move(dx, dy, playArea);
        }

        private void HandleFiring()
        {
            if (fireCooldown > 0) fireCooldown--;

            if (FireHeld && fireCooldown == 0)
            {
                int centre = player.Left + player.Width / 2;

                if (BulletMode == BulletMode.Single)
                {
                    CreateBullet(centre);                      
                }
                else
                {
                    CreateBullet(player.Left + player.Width / 4);       
                    CreateBullet(player.Left + player.Width * 3 / 4);   
                }

                fireCooldown = FireDelay;
            }
        }
        private void CreateBullet(int centreX)
        {
            int x = centreX - Bullet.BulletWidth / 2;
            int y = player.Top - Bullet.BulletHeight;

            Bullet bullet = new Bullet(images.Bullet, x, y);
            bullet.AddTo(container);
            bullets.Add(bullet);
        }

        private void MoveBullets()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Move();

                if (bullets[i].IsAbove(playArea.Top))
                {
                    bullets[i].Destroy();
                    bullets.RemoveAt(i);
                }
            }
        }

        private void SpawnEnemies()
        {
            LevelInfo level = levels[levelIndex];

            spawnCooldown++;

            if (spawnCooldown >= level.SpawnDelay && enemies.Count < level.MaxEnemies)
            {
                spawnCooldown = 0;

                int x = random.Next(playArea.Left, playArea.Right - Enemy.ShipWidth);
                int y = playArea.Top - Enemy.ShipHeight;  

                Enemy enemy = new Enemy(images.Enemy, x, y, level.EnemySpeed);
                enemy.AddTo(container);
                enemies.Add(enemy);
            }
        }

        private void MoveEnemies()
        {
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                enemies[i].Move();

                if (enemies[i].IsBelow(playArea.Bottom))
                {
                    enemies[i].Destroy();
                    enemies.RemoveAt(i);
                }
            }
        }

        private void CheckBulletHitsEnemy()
        {
            for (int b = bullets.Count - 1; b >= 0; b--)
            {
                for (int e = enemies.Count - 1; e >= 0; e--)
                {
                    if (bullets[b].HitBox.IntersectsWith(enemies[e].HitBox))
                    {
                        bullets[b].Destroy();
                        bullets.RemoveAt(b);
                        enemies[e].Destroy();
                        enemies.RemoveAt(e);

                        kills++;
                        score += PointsPerKill;

                        if (kills >= levels[levelIndex].KillTarget)
                        {
                            FinishLevel();
                            return;
                        }

                        break;   
                    }
                }
            }
        }

        private void CheckEnemyHitsPlayer()
        {
            foreach (Enemy enemy in enemies)
            {
                if (enemy.HitBox.IntersectsWith(player.HitBox))
                {
                    player.Hide();
                    state = GameState.GameOver;
                    return;
                }
            }
        }

        private void FinishLevel()
        {
            ClearObjects();

            if (levelIndex == levels.Length - 1)
            {
                state = GameState.Won;           
            }
            else
            {
                state = GameState.LevelComplete;  
                pauseCounter = LevelPauseTicks;
            }
        }
    }
}
