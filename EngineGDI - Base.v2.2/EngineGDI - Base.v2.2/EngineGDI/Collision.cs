using System.Drawing;

namespace EngineGDI
{
    // Colisión AABB: compara los rectángulos de dos objetos.
    public static class Collision
    {
        public static bool IsColliding(Transform objectA, Transform objectB)
        {
            RectangleF objectABounds = new RectangleF(
                objectA.Position.x - objectA.Size.x / 2,
                objectA.Position.y - objectA.Size.y / 2,
                objectA.Size.x,
                objectA.Size.y)º;

            RectangleF objectBBounds = new RectangleF(
                objectB.Position.x - objectB.Size.x / 2,
                objectB.Position.y - objectB.Size.y / 2,
                objectB.Size.x,
                objectB.Size.y);

            return objectABounds.IntersectsWith(objectBBounds);
        }

    }
}
