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

        public void Update()
        {
            UpdateLogic();
        }

        public void Render()
        {
            RenderObject();
        }

        protected abstract void UpdateLogic();
        protected abstract void RenderObject();
    }
}

