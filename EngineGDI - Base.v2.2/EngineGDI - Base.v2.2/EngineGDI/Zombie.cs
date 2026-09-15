using EngineGDI;
using System;
using System.Deployment.Application;
using System.IO;

public class Zombie
{
    private string name;
    public Transform Transform { get; set; }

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
    public TextureHandler textureHandler { get; set; }
    public Zombie()
    {
        Transform = new Transform();
        Transform.Size = Program.ZOMBIE_SIZE;
        speed = 0.5f;

        hp = 100;
        textureHandler = new TextureHandler(this.Transform, Program.ZOMBIE_IMG);
    }
    public Zombie(Vector2 transformPosition)
    {
        Transform = new Transform(transformPosition.x,transformPosition.y);
        Transform.Size = Program.ZOMBIE_SIZE;
        speed = 0.5f;
        hp = 100;
        textureHandler = new TextureHandler(this.Transform, Program.ZOMBIE_IMG);
    }

    public void Update()
    {

    }
    public void Render()
    {
        textureHandler.Draw();
    }
}
