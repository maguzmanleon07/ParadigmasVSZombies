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

    public bool IsDead
    {
        get
        {
            return hp <= 0;
        }
    }

    public Zombie()
    {
        Transform = new Transform();
        Transform.Size = Program.ZOMBIE_SIZE;
        speed = 15f;

        hp = 100;
        textureHandler = new TextureHandler(this.Transform, Program.ZOMBIE_IMG);
    }
    public Zombie(Vector2 transformPosition)
    {
        Transform = new Transform(transformPosition.x,transformPosition.y);
        Transform.Size = Program.ZOMBIE_SIZE;
        speed = 15f;
        hp = 100;
        textureHandler = new TextureHandler(this.Transform, Program.ZOMBIE_IMG);
    }

    public void Update()
    {
        Vector2 position = Transform.Position;

        position.x -= speed * Program.deltaTime;

        Transform.Position = position;

        textureHandler.Update(Transform);
    }

    public void ZombieTakeDamage(float damage) 
    {
        hp -= damage;
    }
    public void Render()
    {
        textureHandler.Draw();
    }
}
