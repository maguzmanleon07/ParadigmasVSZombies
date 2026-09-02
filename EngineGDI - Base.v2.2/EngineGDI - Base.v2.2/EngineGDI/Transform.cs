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
        public Vector2 Scale;

        public Transform()
        {
            Position = new Vector2(0,0);
            Scale = new Vector2(1, 1);
        }
        public Transform(float posX, float posY)
        {
            Position = new Vector2(posX, posY);
            Scale = new Vector2(1, 1);
        }
        public Transform(float posX, float posY, float scale)
        {
            Position = new Vector2(posX, posY);
            Scale = new Vector2(scale, scale);
        }
        public Transform(float posX, float posY, float scaX, float scaY)
        {
            Position = new Vector2(posX, posY);
            Scale = new Vector2(scaX, scaY);
        }
    }
}
