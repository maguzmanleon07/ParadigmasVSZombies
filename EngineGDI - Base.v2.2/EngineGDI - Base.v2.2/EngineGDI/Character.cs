using System;

public class Character
{
    public string name;
    public float posx;
    public float posy;
    public float scx;
    public float scy;
    public string texture;
    public float hp;
    public float speed;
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
    public Character(string texture, float posx,float posy,float scx, float scy,float speed)
    {
        this.posx = posx;
        this.posy = posy;
        this.scx = scx;
        this.scy = scy;
        this.speed = speed;

        hp = 100;
        this.texture = texture;
    }

    public void GetDamage(float damage)
    {
        hp -= damage;

        if (hp < 0)
        {
            ToDied();
        }
    }

    void ToDied()
    {
        hp = 100;
    }
}
