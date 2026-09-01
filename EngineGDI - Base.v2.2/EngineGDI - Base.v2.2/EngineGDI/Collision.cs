using System.Drawing;

namespace EngineGDI
{
    // Colisión AABB: compara los rectángulos de dos objetos.
    public static class Collision
    {
        public static bool IsColliding(Cursor character, Zombie enemy)
        {
            RectangleF characterBounds = new RectangleF(
                character.Transform.Position.x,
                character.Transform.Position.y,
                character.Width * character.Transform.Scale.x,
                character.Height * character.Transform.Scale.y);

            RectangleF enemyBounds = new RectangleF(
                enemy.Transform.Position.x,
                enemy.Transform.Position.y,
                enemy.Width * enemy.Transform.Scale.x,
                enemy.Height * enemy.Transform.Scale.y);

            return characterBounds.IntersectsWith(enemyBounds);
        }
    }
}
