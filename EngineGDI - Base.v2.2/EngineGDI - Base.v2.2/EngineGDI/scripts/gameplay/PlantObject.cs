using EngineGDI;
using System;
using System.Data.Common;

namespace EngineGDI
{
    public class PlantObject : GameObject
    {
        //hold for next class
        private float ShotCooldown = 3.14f;
        private float ShotDamage = 25f;
        private float shotTimer;
        //Native to all plants
        public TiledPos TiledPos { get; set; }
        public PlantObject(int column, int row)
        {
            TiledPos = new TiledPos(column, row);
            Transform = new Transform();
            Transform.Position = TiledPos.TiledTransform();
            Transform.Size = Program.PLANT_SIZE;
            shotTimer = ShotCooldown;
            textureHandler = new TextureHandler(this.Transform, Program.PLANT_IMG);
        }
        public override void Update()
        {
            shotTimer -= Program.deltaTime;
            if (shotTimer < 0) shotTimer = 0;

            if (shotTimer == 0)
            {
                // El disparo sale del pool: la planta ya no guarda el suyo
                ProjectileManager.Fire(Transform.Position, ShotDamage);
                shotTimer = ShotCooldown;
            }
        }
        public override void Render()
        {
            textureHandler.Draw();
        }
    }
}