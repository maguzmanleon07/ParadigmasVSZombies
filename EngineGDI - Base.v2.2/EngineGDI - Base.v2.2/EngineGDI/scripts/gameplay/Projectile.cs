using EngineGDI;
using System.Windows.Forms;

namespace EngineGDI
{
    public class Projectile : GameObject
    {
        private string name;
        private float ShotDamage;
        public Vector2 Velocity;
        private float speed;
        public bool enabled;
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

        public Projectile(Vector2 position, float shotDamage)
        {
            Transform = new Transform();
            Velocity = new Vector2(0, 0);
            Transform.Position = position;
            Transform.Size = Program.PROJCTL_SIZE;
            ShotDamage = shotDamage;
            speed = 300;
            enabled = true;
            textureHandler = new TextureHandler(this.Transform, Program.PROJCTL_IMG);
        }
        public override void Update()
        {
            if (enabled)
            {
                Zombie zombie = ZombieManager.CollidingWithAny(Transform);
                if (zombie == null)
                {
                    Velocity = new Vector2(Speed * 1, 0);

                    Transform.Position.x += Velocity.x * Program.deltaTime;
                    if (Transform.Position.x > Program.SCREEN_WIDTH)
                    {
                        enabled = false;
                    }

                    textureHandler.UpdateDimensions(Transform);
                }
                else
                {
                    zombie.ZombieTakeDamage(ShotDamage);
                    enabled = false;
                }
            }
        }
        public override void Render()
        {
            if (enabled)
                textureHandler.Draw();
        }
    }
}
