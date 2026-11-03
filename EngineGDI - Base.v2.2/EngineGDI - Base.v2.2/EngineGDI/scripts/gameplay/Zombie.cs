using EngineGDI;
using System;
using System.Deployment.Application;
using System.IO;

namespace EngineGDI
{
    public class Zombie : GameObject
    {
        private string name;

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

        public Zombie()
        {
            Transform = new Transform();
            Transform.Size = Program.ZOMBIE_SIZE;
            speed = 15f;

            hp = 100;
            textureHandler = new TextureHandler(this.Transform, Program.ZOMBIE_IMG);
        }
        public Zombie(Vector2 transformPosition)
        {
            Transform = new Transform(transformPosition.x, transformPosition.y);
            Transform.Size = Program.ZOMBIE_SIZE;
            speed = 15f;
            hp = 100;
            textureHandler = new TextureHandler(this.Transform, Program.ZOMBIE_IMG);
        }

        public override void Update()
        {
            Vector2 position = Transform.Position;

            position.x -= speed * Program.deltaTime;

            Transform.Position = position;

            textureHandler.UpdateDimensions(Transform);
        }
        public override void Render()
        {
            textureHandler.Draw();
        }
        public void ZombieTakeDamage(float damage)
        {
            hp -= damage;
        }
    }
}