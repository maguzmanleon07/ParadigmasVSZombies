  using System;
using System.Collections.Generic;

namespace EngineGDI
{
    public class ZombieManager
    {
        private static readonly ZombieManager instance = new ZombieManager();

        //const in a random file??/??
        private const int MAX_ZOMBIES = 10;
        private const float SPAWN_TIME = 5f;
        //put these in a config later

        // Los zombies salen de un pool: los que mueren se reciclan para la proxima aparicion.
        // Se crean MAX_ZOMBIES de entrada, asi que en la partida no se construye ninguno.
        private static ObjectPool<Zombie> pool = new ObjectPool<Zombie>(new Factory<Zombie>(), MAX_ZOMBIES);

        // Los zombies que estan en juego (solo lectura)
        public static IReadOnlyList<Zombie> EnemyList { get { return pool.Active; } }

        private static TiledPos tileAlign = new TiledPos(0, 3);
        private static int spawnDirection = 1;

        private static float spawnTimer = 0f;
        private static int zombiesCreated = 0;
        private static int zombiesKilled = 0;

        // Para la UI: cuantos zombies murieron y cuantos hay que matar para ganar
        public static int ZombiesKilled { get { return zombiesKilled; } }
        public static int TotalZombies { get { return MAX_ZOMBIES; } }

        public static ZombieManager Instance
        {
            get
            {
                return instance;
            }
        }

        public static Zombie CollidingWithAny(Transform otherCollider)
        {
            foreach (Zombie enemy in pool.Active)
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

            for (int i = pool.Active.Count - 1; i >= 0; i--)
            {
                Zombie enemy = pool.Active[i];

                enemy.Update();

                if (enemy.Transform.Position.x <= 0)
                {
                    // Un zombie llego al borde izquierdo: derrota
                    GameScreen.EndGame(false);
                    return;
                }

                if (enemy.IsDead)
                {
                    zombiesKilled++;
                    // Vuelve al pool en vez de perderse
                    pool.Release(enemy);
                }
            }

            if (zombiesCreated >= MAX_ZOMBIES && pool.ActiveCount == 0)
            {
                // Ya salieron todos los zombies y no queda ninguno: victoria
                GameScreen.EndGame(true);
            }
        }

        // Vuelve todo al estado de una partida nueva
        public static void Reset()
        {
            pool.ReleaseAll();
            tileAlign = new TiledPos(0, 3);
            spawnDirection = 1;
            spawnTimer = 0f;
            zombiesCreated = 0;
            zombiesKilled = 0;
        }

        private static void SpawnZombie()
        {

            float spawnX = Program.SCREEN_WIDTH + 50;
            float spawnY = tileAlign.TiledTransform().y;
            if (!tileAlign.MoveTile(0, spawnDirection)) spawnDirection = spawnDirection * -1;

            Zombie zombie = pool.Get();
            zombie.Spawn(new Vector2(spawnX, spawnY));
            zombiesCreated++;
        }

        public static void RenderAll()
        {
            foreach (Zombie enemy in pool.Active)
                enemy.Render();
        }
    }
}
