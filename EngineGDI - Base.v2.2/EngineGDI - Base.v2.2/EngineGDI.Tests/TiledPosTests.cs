using EngineGDI;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EngineGDI.Tests
{
    // La grilla: 9 columnas x 5 filas sobre una ventana de 1024 x 780
    [TestClass]
    public class TiledPosTests
    {
        private const float CELL_WIDTH = 1024f / 9f;    // 113,78 px
        private const float CELL_HEIGHT = 780f / 5f;    // 156 px

        [TestMethod]
        public void TiledTransform_PrimeraCasilla_DevuelveSuCentro()
        {
            TiledPos tile = new TiledPos(0, 0);

            Vector2 center = tile.TiledTransform();

            Assert.AreEqual(CELL_WIDTH / 2, center.x, 0.01f);
            Assert.AreEqual(CELL_HEIGHT / 2, center.y, 0.01f);
        }

        [TestMethod]
        public void TiledTransform_UltimaCasilla_DevuelveSuCentro()
        {
            TiledPos tile = new TiledPos(8, 4);

            Vector2 center = tile.TiledTransform();

            // La ultima columna termina justo en el borde derecho de la ventana
            Assert.AreEqual(1024f - CELL_WIDTH / 2, center.x, 0.01f);
            Assert.AreEqual(780f - CELL_HEIGHT / 2, center.y, 0.01f);
        }

        [TestMethod]
        public void MoveTile_DentroDeLaGrilla_SeMueveYDevuelveTrue()
        {
            TiledPos tile = new TiledPos(0, 0);

            bool moved = tile.MoveTile(1, 2);

            Assert.IsTrue(moved);
            Assert.AreEqual(1, tile.c);
            Assert.AreEqual(2, tile.r);
        }

        [TestMethod]
        public void MoveTile_FueraPorIzquierdaOArriba_NoSeMueve()
        {
            TiledPos tile = new TiledPos(0, 0);

            Assert.IsFalse(tile.MoveTile(-1, 0));
            Assert.IsFalse(tile.MoveTile(0, -1));
            Assert.AreEqual(0, tile.c);
            Assert.AreEqual(0, tile.r);
        }

        [TestMethod]
        public void MoveTile_FueraPorDerechaOAbajo_NoSeMueve()
        {
            TiledPos tile = new TiledPos(8, 4);

            Assert.IsFalse(tile.MoveTile(1, 0));
            Assert.IsFalse(tile.MoveTile(0, 1));
            Assert.AreEqual(8, tile.c);
            Assert.AreEqual(4, tile.r);
        }
    }
}
