using EngineGDI;
using System.Windows.Forms;

public class Projectile
{
    private string name;

    public Transform Transform { get; set; }
    public Vector2 Velocity;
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

    public Projectile(Vector2 position)
    {
        Transform = new Transform();
        Velocity = new Vector2(0, 0);
        Transform.Position = position;
        // cambia esto
        Transform.Size = Program.CURSOR_SIZE;
        speed = 300;
        // cambia textura
        textureHandler = new TextureHandler(this.Transform, Program.CURSOR_IMG);
    }
    public void Update()
    {
        Velocity = new Vector2(0, 0);
        Velocity.x = Speed * 1;
        // la velocidad solo se aplica si el jugador no esta collisionando con ningun zombie
        if (Program.zombieManager.CollidingWithAny(GameManager.cursor) == null)
        {
            //contact zombie and then destroy self
            //THIS PROJECTILE SHOULD PHASE THROUGH OBJECTS
        }
        //improve this check for moving out of bounds later (using manual value of SCREEN WIDTH right now)
        if (Transform.Position.x > 1024)

        textureHandler.Update(Transform);
    }
    public void Render()
    {
        textureHandler.Draw();
    }
}