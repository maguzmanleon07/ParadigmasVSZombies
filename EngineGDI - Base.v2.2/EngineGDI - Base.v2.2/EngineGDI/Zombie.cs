using EngineGDI;
using System;
using System.Deployment.Application;

public class Zombie
{
    private string name;
    public Transform Transform { get; set; }

    // Tamaño base de Texturas/DONOTDELETE.png
    public float Width { get; set; } = 296;
    public float Height { get; set; } = 291;
    private string texture;
    public string Texture
    {
        get
        {
            return texture;
        }
        set
        {
            texture = value;
        }
    }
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
    public Zombie()
    {
        Transform = new Transform();
        Transform.Position.x = 0;
        Transform.Position.y = 0;
        Transform.Scale.x = 1;
        Transform.Scale.y = 1;
        speed = 0.5f;

        hp = 100;
        texture = "Texturas/DONOTDELETE.png";
    }
    public Zombie(Vector2 transformPosition)
    {
        Transform = new Transform(transformPosition.x,transformPosition.y);
        Transform.Scale = new Vector2(0.35f, 0.35f);
        speed = 0.5f;
        hp = 100;
        texture = "Texturas/DONOTDELETE.png";
    }
    public Zombie(float posX,float posY)
    {
        Transform = new Transform(posX,posY);
        Transform.Scale = new Vector2(0.35f, 0.35f);
        speed = 0.5f;
        hp = 100;
        texture = "Texturas/DONOTDELETE.png";
    }

    public void Update()
    {

    }
    public void Render()
    {
        Engine.Draw(Texture, Transform.Position.x, Transform.Position.y, Transform.Scale.x, Transform.Scale.y, 0, 0, 0);
    }
}
