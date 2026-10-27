using EngineGDI;
using System;
using System.IO;
using System.Windows.Forms;
namespace EngineGDI
{
	public abstract class ScreenObject
	{
        private protected TextureHandler textureHandler { get; set; }
        public ScreenObject()
		{
            Transform transform = new Transform();
            transform.Position = new Vector2(Program.SCREEN_WIDTH / 2, Program.SCREEN_HEIGHT / 2);
            transform.Size = new Vector2(Program.SCREEN_WIDTH, Program.SCREEN_HEIGHT);
            textureHandler = new TextureHandler(transform, "Texturas/DONOTDELETE.png");
        }
		public abstract void Update();
		public abstract void Render();

		private protected void DrawMainBG()
		{
            if(textureHandler.Texture != "Texturas/DONOTDELETE.png")  textureHandler.Draw();
        }
	}
}
