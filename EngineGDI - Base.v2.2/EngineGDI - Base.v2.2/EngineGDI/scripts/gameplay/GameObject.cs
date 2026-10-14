using EngineGDI;
using System;

namespace EngineGDI
{
    public abstract class GameObject
    {
        public Transform Transform { get; set; }
        public TextureHandler textureHandler { get; set; }
        public GameObject()
        {

        }
        public abstract void Update();
        public abstract void Render();
    }
}

