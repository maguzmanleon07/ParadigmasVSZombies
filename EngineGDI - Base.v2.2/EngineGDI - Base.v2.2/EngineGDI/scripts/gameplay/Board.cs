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
            Transform.Position = new Vector2(Program.SCREEN_WIDTH / 2, Program.SCREEN_HEIGHT / 2);
            Transform.Size = new Vector2(Program.SCREEN_WIDTH, Program.SCREEN_HEIGHT);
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