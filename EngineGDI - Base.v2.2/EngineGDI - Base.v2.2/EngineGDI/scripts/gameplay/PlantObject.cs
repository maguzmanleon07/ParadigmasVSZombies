using EngineGDI;
using System;

namespace EngineGDI
{
    public class PlantObject : GameObject
    {
        private float ShotCooldown = 3.14f;
        public float ShotDamage = 25f;
        private float shotTimer;

        // Comando encargado de disparar
        private ICommand shootCommand;

        public TiledPos TiledPos { get; set; }

        public PlantObject(int column, int row)
        {
            TiledPos = new TiledPos(column, row);

            Transform = new Transform();
            Transform.Position = TiledPos.TiledTransform();
            Transform.Size = Program.PLANT_SIZE;

            shotTimer = ShotCooldown;

            textureHandler = new TextureHandler(
                this.Transform,
                Program.PLANT_IMG
            );

            // Creamos el comando asociado a esta planta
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