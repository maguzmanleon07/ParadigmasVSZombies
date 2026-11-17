using EngineGDI;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EngineGDI.Tests
{
    // Un objeto de mentira para probar el pool sin depender de imagenes ni del Engine.
    // Cuenta cuantas veces el pool le llamo a OnGet y OnRelease.
    public class FakePoolable : IPoolable
    {
        public int Gets;
        public int Releases;
        public void OnGet() { Gets++; }
        public void OnRelease() { Releases++; }
    }

    [TestClass]
    public class ObjectPoolTests
    {
        private ObjectPool<FakePoolable> pool;

        // Corre antes de cada test: cada uno arranca con un pool nuevo de 2 objetos libres
        [TestInitialize]
        public void Setup()
        {
            pool = new ObjectPool<FakePoolable>(new Factory<FakePoolable>(), 2);
        }

        [TestMethod]
        public void Constructor_CreaLosObjetosIniciales()
        {
            Assert.AreEqual(2, pool.CreatedCount);
            Assert.AreEqual(2, pool.AvailableCount);
            Assert.AreEqual(0, pool.ActiveCount);
        }

        [TestMethod]
        public void Get_UsaLosPrecreadosSinCrearNuevos()
        {
            pool.Get();
            pool.Get();

            Assert.AreEqual(2, pool.ActiveCount);
            Assert.AreEqual(0, pool.AvailableCount);
            Assert.AreEqual(2, pool.CreatedCount);
        }

        [TestMethod]
        public void Get_LlamaAOnGet()
        {
            FakePoolable item = pool.Get();

            Assert.AreEqual(1, item.Gets);
        }

        [TestMethod]
        public void Get_SinLibres_LePideUnoNuevoAlFactory()
        {
            pool.Get();
            pool.Get();
            pool.Get();

            Assert.AreEqual(3, pool.CreatedCount);
            Assert.AreEqual(3, pool.ActiveCount);
        }

        [TestMethod]
        public void Release_LoDevuelveYLlamaAOnRelease()
        {
            FakePoolable item = pool.Get();

            pool.Release(item);

            Assert.AreEqual(1, item.Releases);
            Assert.AreEqual(0, pool.ActiveCount);
            Assert.AreEqual(2, pool.AvailableCount);
        }

        [TestMethod]
        public void Release_DosVeces_NoLoDuplica()
        {
            FakePoolable item = pool.Get();

            pool.Release(item);
            pool.Release(item);

            Assert.AreEqual(1, item.Releases);
            Assert.AreEqual(2, pool.AvailableCount);
        }

        [TestMethod]
        public void Get_DespuesDeRelease_ReciclaElMismoObjeto()
        {
            FakePoolable item = pool.Get();
            pool.Release(item);

            FakePoolable reciclado = pool.Get();

            Assert.AreSame(item, reciclado);
            Assert.AreEqual(2, reciclado.Gets);
            Assert.AreEqual(2, pool.CreatedCount);
        }

        [TestMethod]
        public void Release_DeUnObjetoAjeno_SeIgnora()
        {
            FakePoolable ajeno = new FakePoolable();

            pool.Release(ajeno);

            Assert.AreEqual(0, ajeno.Releases);
            Assert.AreEqual(2, pool.AvailableCount);
        }

        [TestMethod]
        public void ReleaseAll_DevuelveTodo()
        {
            pool.Get();
            pool.Get();
            pool.Get();

            pool.ReleaseAll();

            Assert.AreEqual(0, pool.ActiveCount);
            Assert.AreEqual(3, pool.AvailableCount);
        }

        [TestMethod]
        public void Active_ListaLosQueEstanEnUso()
        {
            FakePoolable a = pool.Get();
            FakePoolable b = pool.Get();

            CollectionAssert.AreEquivalent(new[] { a, b }, new System.Collections.Generic.List<FakePoolable>(pool.Active));
        }
    }
}
