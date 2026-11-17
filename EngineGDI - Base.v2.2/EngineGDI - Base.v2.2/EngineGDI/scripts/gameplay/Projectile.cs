using EngineGDI;
using System.Windows.Forms;

namespace EngineGDI
{
    public class Projectile : GameObject, IPoolable
    {
        private float ShotDamage;
        public Vector2 Velocity;
        private float speed;
        // true cuando ya pego o salio de la pantalla: ProjectileManager lo devuelve al pool
        public bool IsFinished { get; private set; }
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

        // Constructor sin parametros para que lo pueda crear Factory<Projectile>
        public Projectile()
        {
            Transform = new Transform();
            Velocity = new Vector2(0, 0);
            Transform.Size = Program.PROJCTL_SIZE;
            speed = 300;
            textureHandler = new TextureHandler(this.Transform, Program.PROJCTL_IMG);
        }

        // Lo pone en juego: sale desde position y hace shotDamage de dano
        public void Launch(Vector2 position, float shotDamage)
        {
            Transform.Position = position;
            ShotDamage = shotDamage;
            textureHandler.UpdateDimensions(Transform);
        }

        public void OnGet()
        {
            IsFinished = false;
            Velocity = new Vector2(0, 0);
        }

        public void OnRelease()
        {
            IsFinished = true;
        }

        protected override void UpdateLogic()
        {
            if (IsFinished) return;

            IDamageable target = ZombieManager.CollidingWithAny(Transform);

            if (target == null)
            {
                Velocity = new Vector2(Speed * 1, 0);

                Transform.Position.x += Velocity.x * Program.deltaTime;

                if (Transform.Position.x > Program.SCREEN_WIDTH)
                {
                    IsFinished = true;
                }

                textureHandler.UpdateDimensions(Transform);
            }
            else
            {
                target.TakeDamage(ShotDamage);
                IsFinished = true;
            }
        }
        protected override void RenderObject()
        {
            if (!IsFinished)
                textureHandler.Draw();
        }
    }
}
