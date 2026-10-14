using EngineGDI;
using System;
using System.Windows.Forms;

namespace EngineGDI
{
    public class Board
    {
        private string name;

        public Transform Transform { get; set; }
        private TextureHandler textureHandler { get; set; }
        public Board(float width, float height, string path)
        {
            Transform = new Transform();
            Transform.Position = new Vector2( width/2, height / 2);
            Transform.Size = new Vector2(width, height);
            textureHandler = new TextureHandler(this.Transform,path);
        }
        public void Update()
        {

        }
        public void Render()
        {
            textureHandler.Draw();
        }
    }
}