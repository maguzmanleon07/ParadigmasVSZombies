using EngineGDI;
using System;
using System.Windows.Forms;

public class Character
{
    private string name;

    public Transform Transform { get; set; }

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
    public Character()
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
    public Character(string texture, float posx, float posy, float scx, float scy, float speed)
    {
        Transform = new Transform();
        this.Transform.Position.x = posx;
        this.Transform.Position.y = posy;
        this.Transform.Scale.x = scx;
        this.Transform.Scale.y = scy;
        this.speed = speed;

        hp = 100;
        this.texture = texture;
    }
    public void Update()
    {
        if (Engine.IsKeyDown(Keys.A))
        {
            Transform.Position.x -= Speed * Program.deltaTime;
        }
        if (Engine.IsKeyDown(Keys.D))
        {
            Transform.Position.x += Speed * Program.deltaTime;
        }
        if (Engine.IsKeyDown(Keys.W))
        {
            Transform.Position.y -= Speed * Program.deltaTime;
        }
        if (Engine.IsKeyDown(Keys.S))
        {
            Transform.Position.y += Speed * Program.deltaTime;
        }
    }
    public void Render()
    {
        Engine.Draw(Texture, Transform.Position.x, Transform.Position.y, Transform.Scale.x, Transform.Scale.y, 0, 0, 0);
    }
}
