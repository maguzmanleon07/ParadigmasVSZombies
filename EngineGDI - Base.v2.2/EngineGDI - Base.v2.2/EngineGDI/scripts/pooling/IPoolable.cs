namespace EngineGDI
{
    // Lo que tiene que saber hacer un objeto para poder reciclarse en un ObjectPool
    public interface IPoolable
    {
        // Se llama cuando el pool lo entrega: tiene que quedar como recien creado
        void OnGet();

        // Se llama cuando vuelve al pool: deja de usarse hasta el proximo Get()
        void OnRelease();
    }
}
