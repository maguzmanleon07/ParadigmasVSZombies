using EngineGDI;
using System;
using System.IO;
using System.Windows.Forms;

public class Cursor
{
    private string name;

    public Transform Transform { get; set; }
    public Vector2 Velocity;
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

    public Cursor()
    {
        Transform = new Transform();
        Velocity = new Vector2(0,0);
        Transform.Position = Program.CURSOR_START_POS;
        Transform.Size = Program.CURSOR_SIZE;
        speed = 300;
        hp = 100;
        textureHandler = new TextureHandler(this.Transform, Program.CURSOR_IMG);
    }
    public void Update()
    {
        Velocity = new Vector2 (0,0);
        if (Engine.IsKeyDown(Keys.A)||Engine.IsKeyDown(Keys.Left))
        {
            Velocity.x = Speed * -1;
        }
        if (Engine.IsKeyDown(Keys.D)|| Engine.IsKeyDown(Keys.Right))
        {
            Velocity.x = Speed * 1;
        }
        if (Engine.IsKeyDown(Keys.W)|| Engine.IsKeyDown(Keys.Up))
        {
            Velocity.y = Speed * -1;
        }
        if (Engine.IsKeyDown(Keys.S)|| Engine.IsKeyDown(Keys.Down))
        {
            Velocity.y = Speed * 1;
        }

        // la velocidad solo se aplica si el jugador no esta collisionando con ningun zombie
        if (Program.zombieManager.CollidingWithAny(Program.cursor) == null)
        {
            Transform.Position.x += Velocity.x * Program.deltaTime;
            Transform.Position.y += Velocity.y * Program.deltaTime;
        }

        textureHandler.Update(Transform);
    }
    public void Render()
    {
        textureHandler.Draw();
    }
}
