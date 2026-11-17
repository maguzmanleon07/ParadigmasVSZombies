using EngineGDI;
using System;
using System.Deployment.Application;
using System.IO;

namespace EngineGDI
{
    public class Zombie : GameObject, IPoolable, IDamageable

    {
        private const float START_HP = 100;
        private const float START_SPEED = 15f;

        private float hp;
        private float speed;
        public float Speed
        {
            get
            {
                return speed;
            }
            set
            {
                speed = value;
            }
        }
        public bool IsDead
        {
            get
            {
                return hp <= 0;
            }
        }

        // Constructor sin parametros para que lo pueda crear Factory<Zombie>
        public Zombie()
        {
            Transform = new Transform();
            Transform.Size = Program.ZOMBIE_SIZE;
            speed = START_SPEED;

            hp = START_HP;
            textureHandler = new TextureHandler(this.Transform, Program.ZOMBIE_IMG);
        }
        public Zombie(Vector2 transformPosition)
        {
            Transform = new Transform(transformPosition.x, transformPosition.y);
            Transform.Size = Program.ZOMBIE_SIZE;
            speed = START_SPEED;
            hp = START_HP;
            textureHandler = new TextureHandler(this.Transform, Program.ZOMBIE_IMG);
        }

        // Lo ubica en position: se usa despues de sacarlo del pool
        public void Spawn(Vector2 position)
        {
            Transform.Position = position;
            textureHandler.UpdateDimensions(Transform);
        }

        // Un zombie reciclado vuelve con la vida y la velocidad de uno nuevo
        public void OnGet()
        {
            hp = START_HP;
            speed = START_SPEED;
        }

        public void OnRelease()
        {
        }

        protected override void UpdateLogic()
        {
            Vector2 position = Transform.Position;

            position.x -= speed * Program.deltaTime;

            Transform.Position = position;

            textureHandler.UpdateDimensions(Transform);
        }

        protected override void RenderObject()
        {
            textureHandler.Draw();
        }
        public void TakeDamage(float damage)
        {
            hp -= damage;
        }
    }
}