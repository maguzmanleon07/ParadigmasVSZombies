using EngineGDI;
using System;
using System.IO;
using System.Windows.Forms;

public class Cursor
{
    private string name;
    private float MovementCooldown = 0.125f;
    private float movementTimer;
    public TiledPos TiledPos { get; set; }
    public Transform Transform { get; set; }
    public TextureHandler textureHandler { get; set; }

    private bool is_active = true;

    public Cursor()
    {
        Transform = new Transform();
        TiledPos = new TiledPos(0, 0);
        movementTimer = MovementCooldown;
        Transform.Position = TiledPos.TiledTransform();
        Transform.Size = Program.CURSOR_SIZE;
        textureHandler = new TextureHandler(this.Transform, Program.CURSOR_IMG);
    }
    public void Update()
    {
        if (!is_active)
            return;

        movementTimer -= Program.deltaTime;
        if (movementTimer < 0) movementTimer = 0;

        if (movementTimer == 0)
        {
            if (Engine.IsKeyDown(Keys.A) || Engine.IsKeyDown(Keys.Left))
            {
                if (TiledPos.MoveTile(-1, 0))
                {
                    Transform.Position = TiledPos.TiledTransform();
                    movementTimer = MovementCooldown;
                }
                else
                {
                    //implement error feedbacklater
                }

            }
            if (Engine.IsKeyDown(Keys.D) || Engine.IsKeyDown(Keys.Right))
            {
                if (TiledPos.MoveTile(1, 0))
                {
                    Transform.Position = TiledPos.TiledTransform();
                    movementTimer = MovementCooldown;
                }
                else
                {
                    //implement error feedbacklater
                }
            }
            if (Engine.IsKeyDown(Keys.W) || Engine.IsKeyDown(Keys.Up))
            {
                if (TiledPos.MoveTile(0, -1))
                {
                    Transform.Position = TiledPos.TiledTransform();
                    movementTimer = MovementCooldown;
                }
                else
                {
                    //implement error feedbacklater
                }
            }
            if (Engine.IsKeyDown(Keys.S) || Engine.IsKeyDown(Keys.Down))
            {
                if (TiledPos.MoveTile(0, 1))
                {
                    Transform.Position = TiledPos.TiledTransform();
                    movementTimer = MovementCooldown;
                }
                else
                {
                    //implement error feedbacklater
                }
            }
        }

        textureHandler.Update(Transform);
    }
    public void Render()
    {
        if (!is_active)
            return;
        textureHandler.Draw();
    }
}
