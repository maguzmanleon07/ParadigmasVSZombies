namespace EngineGDI
{
    // Todos los disparos del juego salen de un mismo pool
    public static class ProjectileManager
    {
        // 9 x 5 plantas con un disparo cada 3,14 s: 20 alcanzan para casi todo,
        // y si faltan el pool crea mas
        private const int INITIAL_PROJECTILES = 20;

        private static ObjectPool<Projectile> pool =
            new ObjectPool<Projectile>(new Factory<Projectile>(), INITIAL_PROJECTILES);

        public static int ActiveCount { get { return pool.ActiveCount; } }

        public static void Fire(Vector2 position, float damage)
        {
            Projectile projectile = pool.Get();
            projectile.Launch(position, damage);
        }

        public static void UpdateAll()
        {
            // De atras para adelante, porque Release saca elementos de la lista
            for (int i = pool.Active.Count - 1; i >= 0; i--)
            {
                Projectile projectile = pool.Active[i];
                projectile.Update();
                if (projectile.IsFinished)
                {
                    pool.Release(projectile);
                }
            }
        }

        public static void RenderAll()
        {
            foreach (Projectile projectile in pool.Active)
            {
                projectile.Render();
            }
        }

        public static void Reset()
        {
            pool.ReleaseAll();
        }
    }
}
