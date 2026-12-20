namespace SpaceShooterGame
{

    public class LevelInfo
    {
        public int Number { get; private set; }         
        public string Name { get; private set; }       
        public int KillTarget { get; private set; }    
        public int EnemySpeed { get; private set; }     
        public int MaxEnemies { get; private set; }     
        public int SpawnDelay { get; private set; }     

        public LevelInfo(int number, string name, int killTarget,
                         int enemySpeed, int maxEnemies, int spawnDelay)
        {
            Number = number;
            Name = name;
            KillTarget = killTarget;
            EnemySpeed = enemySpeed;
            MaxEnemies = maxEnemies;
            SpawnDelay = spawnDelay;
        }
    }
}
