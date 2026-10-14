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
        // double temp
        private Projectile projectile;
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
            projectile = new Projectile(Transform.Position, ShotDamage);
        }
        public override void Update()
        {
            projectile.Update();

            shotTimer -= Program.deltaTime;
            if (shotTimer < 0) shotTimer = 0;

            if (shotTimer == 0)
            {
                projectile.enabled = false;
                projectile.Transform.Position = Transform.Position;
                projectile.enabled = true;
                shotTimer = ShotCooldown;
            }
        }
        public override void Render()
        {
            projectile.Render();
            textureHandler.Draw();
        }
    }
}