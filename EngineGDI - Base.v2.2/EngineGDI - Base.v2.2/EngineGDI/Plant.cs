using EngineGDI;
using System;
using System.Deployment.Application;
using System.IO;

public class Plant
{
    private string name;
    private float ShotCooldown = 3.14f;
    private float ShotDamage = 25f;
    public Transform Transform { get; set; }
    public TiledPos TiledPos { get; set; }

    private float hp = 0;
    private float shotTimer;
    public TextureHandler textureHandler { get; set; }
    private Projectile projectile;
    public Plant(int column, int row)
    {
        TiledPos = new TiledPos(column, row);
        Transform = new Transform();
        Transform.Position = TiledPos.TiledTransform();
        Transform.Size = Program.PLANT_SIZE;
        hp = 100;
        shotTimer = ShotCooldown;
        textureHandler = new TextureHandler(this.Transform, Program.PLANT_IMG);
        projectile = new Projectile(Transform.Position,ShotDamage);
    }

    public void Update()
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
    public void Render()
    {
        projectile.Render();
        textureHandler.Draw();
    }
}
