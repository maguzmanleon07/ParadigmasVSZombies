using EngineGDI;
using System;
using System.Windows.Forms;

public class Tablero
{
    private string name;

    public Transform Transform { get; set; }
    private TextureHandler texture { get; set; }
    public Tablero(float posX, float posY)
    {
        Transform = new Transform();
        Transform.Position.x = posX;
        Transform.Position.y = posY;
        Transform.Scale.x = 100;
        Transform.Scale.y = 100;
        
        texture = new TextureHandler(this.Transform,"Texturas/lawn.png");
    }
    public void Update()
    {
        
    }
    public void Render()
    {
        Engine.Draw(texture.Texture, texture.Pivot.x, texture.Pivot.y, texture.Width, texture.Height, 0, 0, 0);
    }
}
