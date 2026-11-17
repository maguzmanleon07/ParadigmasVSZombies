using EngineGDI;
using System;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;

public class TextureHandler
{
    protected float imgWidth;
    protected float imgHeight;
    public Vector2 Pivot;
    public Vector2 Offset;
    public float Width { get; set; }
    public float Height { get; set; }
    public float Angle  { get; set; }
    //texture is read only
    private string Texture;
    public string texture { get{ return Texture; }}
    public TextureHandler(Transform transform, string path)
	{
        //La textura es guardada en el texture handler
        Texture = path;
        LoadSize();
        //transform contiene el numero de pixeles que queremos que la imagen ocupe
        //este codigo calcula la escala que vamos a meter en Draw() para que se exactamente ese tamaño
        Width = transform.Size.x / imgWidth;
        Height = transform.Size.y / imgHeight;
        //transform contiene la posicion al centro del objeto
        //pivot es la posicion en la esquina usada para la funcion Draw()
        Pivot.x = transform.Position.x - transform.Size.x/2;
        Pivot.y = transform.Position.y - transform.Size.y/2;
        Angle = 0;
        Offset = new Vector2(0,0);
    }
    public virtual void UpdateDimensions(Transform transform)
    {
        Width = transform.Size.x / imgWidth;
        Height = transform.Size.y / imgHeight;
        Pivot.x = transform.Position.x - transform.Size.x / 2;
        Pivot.y = transform.Position.y - transform.Size.y / 2;
    }
    public void UpdateTexture(string path, Transform transform)
    {
        //Si es la misma textura no hace falta volver a buscar su tamano
        if (path != Texture)
        {
            Texture = path;
            LoadSize();
        }
        UpdateDimensions(transform);
    }

    //El tamano sale de la cache del Enginepara : el archivo se lee una sola vez en todo el juego
    //antes se abria dos veces con Image.FromFile en cada llamada y nunca se liberaba
    private void LoadSize()
    {
        Size size = Engine.GetTextureSize(Texture);
        imgWidth = size.Width;
        imgHeight = size.Height;
    }

    public virtual void Draw()
    {
        Engine.Draw(Texture, Pivot.x, Pivot.y, Width, Height, Angle, Offset.x, Offset.y);
    }
}
