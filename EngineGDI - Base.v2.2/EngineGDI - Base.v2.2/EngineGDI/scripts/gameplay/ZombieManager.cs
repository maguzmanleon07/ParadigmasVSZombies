using System;
using System.Collections.Generic;

namespace EngineGDI
{
    public class ZombieManager
    {
        private static readonly ZombieManager instance = new ZombieManager();

        public static List<Zombie> EnemyList = new List<Zombie>();
        private static TiledPos tileAlign = new TiledPos(0, 3);
        private static int spawnDirection = 1;

        private static float spawnTimer = 0f;
        private static int zombiesCreated = 0;

        //const in a random file??/??
        private const int MAX_ZOMBIES = 10;
        private const float SPAWN_TIME = 5f;
        //put these in a config later

        public static ZombieManager Instance
        {
            get
            {
                return instance;
            }
        }
        
        public static void AddEnemy(Zombie enemy)
        {
            if (enemy != null)
            {
                EnemyList.Add(enemy);
                zombiesCreated++;
            }
        }

        public static Zombie CollidingWithAny(Transform otherCollider)
        {
            foreach (Zombie enemy in EnemyList)
            {
                if (Collision.IsColliding(otherCollider, enemy.Transform))
                    return enemy;
            }

            return null;
        }

        public static void UpdateAll()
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
                    //trigger loose
                    return;
                }

                if (enemy.IsDead)
                {
                    EnemyList.RemoveAt(i);
                }
            }

            if (zombiesCreated >= MAX_ZOMBIES && EnemyList.Count == 0)
            {
                //trigger win
            }
        }

        private static void SpawnZombie()
        {
            
            float spawnX = 1024 + 50;
            float spawnY = tileAlign.TiledTransform().y;
            if (!tileAlign.MoveTile(0, spawnDirection)) spawnDirection = spawnDirection * -1;


            Zombie zombie = new Zombie(
                new Vector2(spawnX, spawnY)
            );

            AddEnemy(zombie);
        }

        public static void RenderAll()
        {
            foreach (Zombie enemy in EnemyList)
                enemy.Render();
        }
    }
}