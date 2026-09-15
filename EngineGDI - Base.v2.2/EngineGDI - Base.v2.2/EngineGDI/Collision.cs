using System.Drawing;

namespace EngineGDI
{
    // Collision AABB: compares the rectangles of both objects
    public static class Collision
    {
        public static bool IsColliding(Transform objectA, Transform objectB)
        {
            RectangleF objectABounds = new RectangleF(
                objectA.Position.x - objectA.Size.x / 2,
                objectA.Position.y - objectA.Size.y / 2,
                objectA.Size.x,
                objectA.Size.y);

            RectangleF objectBBounds = new RectangleF(
                objectB.Position.x - objectB.Size.x / 2,
                objectB.Position.y - objectB.Size.y / 2,
                objectB.Size.x,
                objectB.Size.y);

            return objectABounds.IntersectsWith(objectBBounds);
        }

    }
}
