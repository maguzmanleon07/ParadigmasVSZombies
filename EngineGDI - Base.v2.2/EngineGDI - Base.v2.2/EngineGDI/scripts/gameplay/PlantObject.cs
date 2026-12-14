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

        public TiledPos TiledPos { get; set; }

        public PlantObject(int column, int row,
     PlantType type = PlantType.Normal)
        {
            Type = type;

            TiledPos = new TiledPos(column, row);

            Transform = new Transform();
            Transform.Position = TiledPos.TiledTransform();
            Transform.Size = Program.PLANT_SIZE;

            string plantTexture;

            if (Type == PlantType.Normal)
            {
                ShotCooldown = 3f;
                ShotDamage = 25f;
                plantTexture = Program.PLANT_IMG;
            }
            else
            {
                ShotCooldown = 5f;
                ShotDamage = 50f;
                plantTexture = Program.PLANT2_IMG;
            }

            shotTimer = ShotCooldown;

            textureHandler = new TextureHandler(
                this.Transform,
                plantTexture
            );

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
            textureHandler.Draw();
        }
    }
}