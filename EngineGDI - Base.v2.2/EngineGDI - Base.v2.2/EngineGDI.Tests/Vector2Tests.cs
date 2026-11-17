using EngineGDI;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EngineGDI.Tests
{
    // El ejercicio de TDD del documento de la materia: estos tests se escribieron
    // ANTES que Vector2.ToString(). Primero fallaron (rojo) y despues se escribio
    // el metodo para que pasen (verde).
    [TestClass]
    public class Vector2Tests
    {
        [TestMethod]
        public void Constructor_GuardaLosValores()
        {
            Vector2 v = new Vector2(3, 5);

            Assert.AreEqual(3f, v.x, 0.001f);
            Assert.AreEqual(5f, v.y, 0.001f);
        }

        [TestMethod]
        public void ToString_DevuelveLasCoordenadas()
        {
            Vector2 v = new Vector2(3, 5);

            Assert.AreEqual("(3, 5)", v.ToString());
        }

        [TestMethod]
        public void ToString_ConDecimales_UsaPuntoSinImportarElIdiomaDeWindows()
        {
            // En una PC en espanol, 1.5 se escribe "1,5" y quedaria "(1,5, -2,25)": no se entiende
            Vector2 v = new Vector2(1.5f, -2.25f);

            Assert.AreEqual("(1.5, -2.25)", v.ToString());
        }
    }
}
