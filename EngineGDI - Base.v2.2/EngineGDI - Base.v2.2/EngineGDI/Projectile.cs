using EngineGDI;
using System.Windows.Forms;

public class Projectile
{
    private string name;
    public Transform Transform { get; set; }
    public Vector2 Velocity;
    private float speed;
    public bool enabled;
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

    public Projectile(Vector2 position)
    {
        Transform = new Transform();
        Velocity = new Vector2(0, 0);
        Transform.Position = position;
        Transform.Size = Program.PROJCTL_SIZE;
        speed = 300;
        enabled = true;
        textureHandler = new TextureHandler(this.Transform, Program.PROJCTL_IMG);
    }
    public void Update()
    {
        if(enabled)
        { 
            Velocity = new Vector2(Speed * 1, 0);

            Transform.Position.x += Velocity.x * Program.deltaTime;
            //improve this check for moving out of bounds later (using manual value of SCREEN WIDTH right now)
            if (Transform.Position.x > Program.SCREEN_WIDTH)
            {
                enabled = false;
            }

            textureHandler.Update(Transform);
        }
    }
    public void Render()
    {
        if(enabled)
        textureHandler.Draw();
    }
}