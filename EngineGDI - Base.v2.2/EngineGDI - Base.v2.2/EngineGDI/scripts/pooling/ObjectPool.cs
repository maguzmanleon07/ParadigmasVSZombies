using System.Collections.Generic;

namespace EngineGDI
{
    // Object Pool generico: en vez de crear y tirar objetos todo el tiempo,
    // los guarda y los vuelve a entregar. Solo crea uno nuevo (con el factory)
    // cuando no le queda ninguno libre.
    public class ObjectPool<T> where T : class, IPoolable
    {
        private readonly IFactory<T> factory;
        private readonly Stack<T> available = new Stack<T>();
        private readonly List<T> active = new List<T>();

        // Los objetos que estan en uso ahora (solo lectura: se sacan con Release)
        public IReadOnlyList<T> Active { get { return active; } }
        public int ActiveCount { get { return active.Count; } }
        public int AvailableCount { get { return available.Count; } }
        // Cuantos objetos construyo el factory en total, para ver si el pool alcanza
        public int CreatedCount { get; private set; }

        // initialSize: cuantos objetos se crean de entrada, para no crearlos en medio del juego
        public ObjectPool(IFactory<T> factory, int initialSize = 0)
        {
            this.factory = factory;
            for (int i = 0; i < initialSize; i++)
            {
                available.Push(CreateNew());
            }
        }

        public T Get()
        {
            T item = available.Count > 0 ? available.Pop() : CreateNew();
            item.OnGet();
            active.Add(item);
            return item;
        }

        public void Release(T item)
        {
            // Si no estaba en uso (ya se devolvio, o es de otro pool) no se hace nada:
            // devolverlo dos veces lo dejaria repetido en la pila
            if (!active.Remove(item)) return;
            item.OnRelease();
            available.Push(item);
        }

        // Devuelve todo lo que esta en uso, por ejemplo al empezar una partida nueva
        public void ReleaseAll()
        {
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Release(active[i]);
            }
        }

        private T CreateNew()
        {
            CreatedCount++;
            return factory.Create();
        }
    }
}
