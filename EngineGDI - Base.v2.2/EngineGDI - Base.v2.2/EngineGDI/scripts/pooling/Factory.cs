namespace EngineGDI
{
    // Factory: quien necesita objetos de tipo T los pide con Create()
    // y no sabe (ni le importa) como se construyen
    public interface IFactory<T>
    {
        T Create();
    }

    // Factory generico: sirve para cualquier clase que tenga un constructor sin parametros.
    // Si un tipo necesita una receta especial, se escribe otra clase que implemente IFactory<T>.
    public class Factory<T> : IFactory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
}
