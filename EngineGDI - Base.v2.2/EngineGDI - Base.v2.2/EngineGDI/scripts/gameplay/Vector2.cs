using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EngineGDI
{
    public struct Vector2
    {
        public float x;
        public float y;

        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        // "(3, 5)". InvariantCulture: los decimales van siempre con punto ("(1.5, -2.25)"),
        // aunque Windows este en espanol y use coma.
        public override string ToString()
        {
            return string.Format(System.Globalization.CultureInfo.InvariantCulture, "({0}, {1})", x, y);
        }
    }
}
