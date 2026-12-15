using EngineGDI;
using System;

namespace EngineGDI
{
    public class PlantObject : GameObject
    {
        private float ShotCooldown;
        public float ShotDamage;
        private float shotTimer;

        public PlantType Type { get; private set; }

        // Comando encargado de disparar
        private ICommand shootCommand;
        private AnimationHandler animatedPlant;
        private float animOffset;
        public TiledPos TiledPos { get; set; }

        public PlantObject(int column, int row,
     PlantType type = PlantType.Normal)
        {
            Type = type;

            TiledPos = new TiledPos(column, row);

            Transform = new Transform();
            
            Vector2 positionOffset = new Vector2(); 

            string plantTexture;
            int plantFrames;

            if (Type == PlantType.Normal)
            {
                Transform.Size = new Vector2(Program.PLANT_SIZE.x * 1.15f, Program.PLANT_SIZE.y * 1.15f);
                ShotCooldown = 3f;
                ShotDamage = 25f;
                plantTexture = "Texturas/Animations/Normal";
                plantFrames = 62;
                animOffset = 3f;
                positionOffset = new Vector2(5, 0);
            }
            else
            {
                Transform.Size = new Vector2(Program.PLANT_SIZE.x * 2, Program.PLANT_SIZE.y);
                ShotCooldown = 5f;
                //si modificas este valor tienes que cambiar projectile.cs para que cambie sprites con el valor de dano nuevo
                ShotDamage = 50f;
                //este aqui ^^^^
                plantTexture = "Texturas/Animations/Goop";
                plantFrames = 67;
                animOffset = 0.8955f;
                positionOffset = new Vector2(50,0);
            }
            Vector2 baseTilePos = TiledPos.TiledTransform();
            Transform.Position =  new Vector2(baseTilePos.x + positionOffset.x, baseTilePos.y + positionOffset.y);
            shotTimer = animOffset;
            /*
            textureHandler = new TextureHandler(
                this.Transform,
                plantTexture
            );
            */
            animatedPlant = new AnimationHandler(Transform, plantTexture);
            animatedPlant.Load("shoot", plantFrames, ShotCooldown/(plantFrames * 0.01f), true);
            animatedPlant.Play();


            shootCommand = new ShootCommand(this);
        }

        protected override void UpdateLogic()
        {
            shotTimer -= Program.deltaTime;

            if (shotTimer < 0)
                shotTimer = 0;

            if (shotTimer == 0)
            {
                shootCommand.Execute();
                shotTimer = ShotCooldown;
            }
        }

        protected override void RenderObject()
        {
            animatedPlant.Draw();
        }
    }
}