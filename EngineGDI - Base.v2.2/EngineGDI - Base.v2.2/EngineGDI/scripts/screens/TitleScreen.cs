using EngineGDI;
using System;
using System.IO;
using System.Windows.Forms;
namespace EngineGDI
{ 
    public class TitleScreen : ScreenObject
    {
        private int selectedMenuIndex = 0;
        private AnimationHandler testExplosion;
        public TitleScreen()
        {
            selectedMenuIndex = 0;
            testExplosion = new AnimationHandler(new Transform(500, 500,500,500),"Texturas/Animations/explosion");
            testExplosion.Load("explode", 17, 8f, true);
            testExplosion.Play();
        }

        public override void Update()
        {
            if (InputManager.exitMenu)
            {
                Application.Exit();
            }
            if (InputManager.down)
            {
                selectedMenuIndex = (selectedMenuIndex + 1) % 3;
            }
            if (InputManager.up)
            {
                selectedMenuIndex = (selectedMenuIndex - 1 + 3) % 3;
            }

            if (InputManager.enter)
            {
                switch (selectedMenuIndex)
                {
                    case 0:
                        ScreenManager.Reset(ScreenIndex.Game);
                        ScreenManager.Switch(ScreenIndex.Game);
                        break;
                    case 1:
                        ScreenManager.Reset(ScreenIndex.Option);
                        ScreenManager.Switch(ScreenIndex.Option);
                        break;
                    case 2:
                        Application.Exit();
                        break;

                }
            }
        }
        public override void Render()
        {
            textureHandler.UpdateTexture(Program.UI_DIR + "menu_" + selectedMenuIndex + ".png", this.Transform);
            DrawMainBG();
            testExplosion.Draw();
        }
    }
}

