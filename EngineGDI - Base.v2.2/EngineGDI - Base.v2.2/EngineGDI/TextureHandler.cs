using EngineGDI;
using System;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;

public class TextureHandler
{
    private float imgWidth;
    private float imgHeight;
    public Vector2 Pivot;
    public float Width { get; set; }
    public float Height { get; set; }
    public string Texture { get; set; }
    public TextureHandler(Transform transform, string path)
	{
        //La textura es guardada en el texture handler
        Texture = path;
        imgWidth = Image.FromFile(Texture).Width;
        imgHeight = Image.FromFile(Texture).Height;
        //transform contiene el numero de pixeles que queremos que la imagen ocupe
        //este codigo calcula la escala que vamos a meter en Draw() para que se exactamente ese tamaño
        Width = transform.Scale.x / imgWidth;
        Height = transform.Scale.y / imgHeight;
        //transform contiene la posicion al centro del objeto
        //Pivot es la posicion en la esquina usada para la funcion Draw()
        Pivot.x = transform.Position.x - transform.Scale.x/2;
        Pivot.y = transform.Position.y - transform.Scale.y/2;
    }
}
