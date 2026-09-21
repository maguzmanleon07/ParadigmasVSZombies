using System.Collections.Generic;

namespace EngineGDI
{
    public class ZombieManager
    {
        public List<Zombie> EnemyList = new List<Zombie>();

        private float spawnTimer = 0f;
        private int zombiesCreated = 0;

        private const int MAX_ZOMBIES = 10;
        private const float SPAWN_TIME = 5f;

        public void AddEnemy(Zombie enemy)
        {
            if (enemy != null)
            {
                EnemyList.Add(enemy);
                zombiesCreated++;
            }
        }

        public Zombie CollidingWithAny(Cursor character)
        {
            foreach (Zombie enemy in EnemyList)
            {
                if (Collision.IsColliding(character.Transform, enemy.Transform))
                    return enemy;
            }

            return null;
        }

        public void UpdateAll()
        {
            spawnTimer += Program.deltaTime;
       
            if (spawnTimer >= SPAWN_TIME && zombiesCreated < MAX_ZOMBIES)
            {
                SpawnZombie();

                spawnTimer = 0f;
            }

            for (int i = EnemyList.Count - 1; i >= 0; i--)
            {
                Zombie enemy = EnemyList[i];

                enemy.Update();

                if (enemy.Transform.Position.x <= 0)
                {
                    Program.Lose();
                    return;
                }

                if (enemy.IsDead)
                {
                    EnemyList.RemoveAt(i);
                }
            }

            if (zombiesCreated >= MAX_ZOMBIES && EnemyList.Count == 0)
            {
                Program.Win();
            }
        }

        private void SpawnZombie()
        {
            float spawnX = 1024 + 50;
            float spawnY = 400;

            Zombie zombie = new Zombie(
                new Vector2(spawnX, spawnY)
            );

            AddEnemy(zombie);
        }

        public void RenderAll()
        {
            foreach (Zombie enemy in EnemyList)
                enemy.Render();
        }
    }
}