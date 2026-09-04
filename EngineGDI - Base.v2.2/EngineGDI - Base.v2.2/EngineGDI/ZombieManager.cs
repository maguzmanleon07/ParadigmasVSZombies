using System.Collections.Generic;

namespace EngineGDI
{
    public class ZombieManager
    {
        public List<Zombie> EnemyList = new List<Zombie>();

        public void AddEnemy(Zombie enemy)
        {
            if (enemy != null)
                EnemyList.Add(enemy);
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
            foreach (Zombie enemy in EnemyList)
                enemy.Update();
        }

        public void RenderAll()
        {
            foreach (Zombie enemy in EnemyList)
                enemy.Render();
        }
    }
}
