using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EngineGDI
{
    public class Transform
    {
        public Vector2 Position;
        public Vector2 Size;

        public Transform()
        {
            Position = new Vector2(0,0);
            Size = new Vector2(1, 1);
        }
        public Transform(float posX, float posY)
        {
            Position = new Vector2(posX, posY);
            Size = new Vector2(1, 1);
        }
        public Transform(float posX, float posY, float size)
        {
            Position = new Vector2(posX, posY);
            Size = new Vector2(size, size);
        }
        public Transform(float posX, float posY, float sizeX, float sizeY)
        {
            Position = new Vector2(posX, posY);
            Size = new Vector2(sizeX, sizeY);
        }
    }
}
