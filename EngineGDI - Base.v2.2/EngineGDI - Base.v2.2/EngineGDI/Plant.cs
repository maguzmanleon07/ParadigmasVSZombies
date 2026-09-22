using EngineGDI;
using System;
using System.Deployment.Application;
using System.IO;

public class Plant
{
    private string name;
    public Transform Transform { get; set; }
    public TiledPos TiledPos { get; set; }

    private float hp = 0;
    public TextureHandler textureHandler { get; set; }
    public Plant(int column, int row)
    {
        TiledPos = new TiledPos(column, row);
        Transform = new Transform();
        Transform.Position = TiledPos.TiledTransform();
        Transform.Size = Program.PLANT_SIZE;
        hp = 100;
        textureHandler = new TextureHandler(this.Transform, Program.PLANT_IMG);
    }

    public void Update()
    {

    }
    public void Render()
    {
        textureHandler.Draw();
    }
}
