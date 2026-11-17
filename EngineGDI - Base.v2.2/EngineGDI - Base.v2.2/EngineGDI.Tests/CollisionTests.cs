using EngineGDI;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EngineGDI.Tests
{
    // Transform guarda el CENTRO y el tamano: (x, y, ancho, alto)
    [TestClass]
    public class CollisionTests
    {
        [TestMethod]
        public void IsColliding_RectangulosSuperpuestos_DevuelveTrue()
        {
            Transform a = new Transform(100, 100, 50, 50);   // de 75 a 125
            Transform b = new Transform(120, 100, 50, 50);   // de 95 a 145

            Assert.IsTrue(Collision.IsColliding(a, b));
        }

        [TestMethod]
        public void IsColliding_RectangulosSeparados_DevuelveFalse()
        {
            Transform a = new Transform(100, 100, 50, 50);
            Transform b = new Transform(300, 100, 50, 50);

            Assert.IsFalse(Collision.IsColliding(a, b));
        }

        [TestMethod]
        public void IsColliding_EsSimetrico()
        {
            Transform a = new Transform(100, 100, 50, 50);
            Transform b = new Transform(120, 110, 50, 50);

            Assert.AreEqual(Collision.IsColliding(a, b), Collision.IsColliding(b, a));
        }

        [TestMethod]
        public void IsColliding_SoloSeTocanLosBordes_DevuelveFalse()
        {
            Transform a = new Transform(100, 100, 50, 50);   // termina en x = 125
            Transform b = new Transform(150, 100, 50, 50);   // empieza en x = 125

            Assert.IsFalse(Collision.IsColliding(a, b));
        }

        [TestMethod]
        public void IsColliding_BalaYZombieEnFilasVecinas_NoChocan()
        {
            // Bala de 50 x 50 en la fila 1 y zombie de 100 x 200 en la fila 2
            Transform bala = new Transform(500, 156 + 78, 50, 50);
            Transform zombie = new Transform(500, 2 * 156 + 78, 100, 200);

            Assert.IsFalse(Collision.IsColliding(bala, zombie));
        }
    }
}
