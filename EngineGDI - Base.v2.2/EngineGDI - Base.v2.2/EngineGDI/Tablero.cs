using EngineGDI;
using System;
using System.Windows.Forms;

public class Tablero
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
    public Tablero()
    {
        Transform = new Transform();
        Transform.Position.x = 0;
        Transform.Position.y = 0;
        Transform.Scale.x = 1;
        Transform.Scale.y = 1;
        texture = "Texturas/lawn.png";
    }
    public void Update()
    {
        
    }
    public void Render()
    {
        Engine.Draw(Texture, Transform.Position.x, Transform.Position.y, Transform.Scale.x, Transform.Scale.y, 0, 0, 0);
    }
}
