using System;

public class Character
{
    private string name;
    private float posx;
    public float Posx
    {
        get
        {
            return posx;
        }
        set
        {
            posx = value;
        }
    }
    private float posy;
    public float Posy
    {
        get
        {
            return posy;
        }
        set
        {
            posy = value;
        }
    }
    private float scx;
    public float Scx
    {
        get
        {
            return scx;
        }
        set
        {
            scx = value;
        }
    }
    private float scy;
    public float Scy
    {
        get
        {
            return scy;
        }
        set
        {
            scy = value;
        }
    }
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
        posx = 0;
        posy = 0;
        scx = 1;
        scy = 1;
        speed = 0.5f;

        hp = 100;
        texture = "Texturas/DONOTDELETE.png";
    }
    public Character(string texture, float posx, float posy, float scx, float scy, float speed)
    {
        this.posx = posx;
        this.posy = posy;
        this.scx = scx;
        this.scy = scy;
        this.speed = speed;

        hp = 100;
        this.texture = texture;
    }
}
