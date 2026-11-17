using EngineGDI;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EngineGDI.Tests
{
    [TestClass]
    public class FactoryTests
    {
        [TestMethod]
        public void Create_DevuelveUnObjeto()
        {
            IFactory<FakePoolable> factory = new Factory<FakePoolable>();

            FakePoolable item = factory.Create();

            Assert.IsNotNull(item);
        }

        [TestMethod]
        public void Create_DevuelveUnObjetoDistintoCadaVez()
        {
            IFactory<FakePoolable> factory = new Factory<FakePoolable>();

            FakePoolable primero = factory.Create();
            FakePoolable segundo = factory.Create();

            Assert.AreNotSame(primero, segundo);
        }

        // Una receta propia: lo que permite IFactory<T> sin tocar el pool
        private class FactoryQueCuenta : IFactory<FakePoolable>
        {
            public int Creados;
            public FakePoolable Create()
            {
                Creados++;
                return new FakePoolable();
            }
        }

        [TestMethod]
        public void Pool_UsaElFactoryQueSeLePasa()
        {
            FactoryQueCuenta factory = new FactoryQueCuenta();

            ObjectPool<FakePoolable> pool = new ObjectPool<FakePoolable>(factory, 3);

            Assert.AreEqual(3, factory.Creados);
        }
    }
}
