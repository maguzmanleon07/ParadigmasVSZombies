using EngineGDI;
using System;
using System.Windows.Forms;

public class Cursor
{
    private string name;

    public Transform Transform { get; set; }

    // Tamaño base de Texturas/test.png
    public float Width { get; set; } = 291;
    public float Height { get; set; } = 173;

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
    public Cursor()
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
    public Cursor(string texture, float posx, float posy, float scx, float scy, float speed)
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
        float previousX = Transform.Position.x;
        float previousY = Transform.Position.y;
        if (Engine.IsKeyDown(Keys.A)||Engine.IsKeyDown(Keys.Left))
        {
            Transform.Position.x -= Speed * Program.deltaTime;
        }
        if (Engine.IsKeyDown(Keys.D)|| Engine.IsKeyDown(Keys.Right))
        {
            Transform.Position.x += Speed * Program.deltaTime;
        }
        if (Engine.IsKeyDown(Keys.W)|| Engine.IsKeyDown(Keys.Up))
        {
            Transform.Position.y -= Speed * Program.deltaTime;
        }
        if (Engine.IsKeyDown(Keys.S)|| Engine.IsKeyDown(Keys.Down))
        {
            Transform.Position.y += Speed * Program.deltaTime;
        }

        // Si el Cursor (character) toca cualquier Zombie (enemy),
        // se cancela el movimiento de este frame.
        if (Program.zombieManager.IsCollidingWithAny(Program.cursor))
        {
            Transform.Position.x = previousX;
            Transform.Position.y = previousY;
            Program.currentMsg = "COLISION: Cursor vs Zombie";
        }
    }
    public void Render()
    {
        Engine.Draw(Texture, Transform.Position.x, Transform.Position.y, Transform.Scale.x, Transform.Scale.y, 0, 0, 0);
    }
}
