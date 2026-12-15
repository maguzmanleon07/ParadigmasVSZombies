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
        private bool exploding;
        private AnimationHandler explosion;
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
            explosion = new AnimationHandler(this.Transform,"Texturas/Animations/explosion");
        }

        // Lo pone en juego: sale desde position y hace shotDamage de dano
        public void Launch(Vector2 position, float shotDamage)
        {
            if (shotDamage == 50) textureHandler.UpdateTexture(Program.PROJCTL_IMG_ALT, Transform);
            else textureHandler.UpdateTexture(Program.PROJCTL_IMG, Transform);
            Transform.Position = position;
            ShotDamage = shotDamage;
            textureHandler.UpdateDimensions(Transform);
            explosion.UpdateDimensions(Transform);
        }

        public void OnGet()
        {
            IsFinished = false;
            exploding = false;
            Transform = new Transform();
            Velocity = new Vector2(0, 0);
            Transform.Size = Program.PROJCTL_SIZE;
            explosion.Load("explode", 17, 4f, false);
        }

        public void OnRelease()
        {
            IsFinished = true;
        }

        protected override void UpdateLogic()
        {
            if (IsFinished || exploding) return;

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
                explosion.UpdateDimensions(Transform);
            }
            else
            {
                target.TakeDamage(ShotDamage);

                Transform explosionTransform = Transform;
                explosionTransform.Position.x += 40;
                if (ShotDamage == 50) explosionTransform.Size = new Vector2(Transform.Size.x * 2, Transform.Size.y * 2);
                explosion.UpdateDimensions(explosionTransform);
                explosion.Play();
                exploding = true;
            }
        }
        protected override void RenderObject()
        {
            if (!exploding && !IsFinished)
                textureHandler.Draw();
            else if (!IsFinished)
            {
                explosion.Draw();
                if(!explosion.animationActive) IsFinished = true;
            }

        }
    }
}
