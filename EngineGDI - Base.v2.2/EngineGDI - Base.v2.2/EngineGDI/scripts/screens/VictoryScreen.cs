using EngineGDI;
using System;
using System.Windows.Forms;
namespace EngineGDI
{
    public class VictoryScreen : ScreenObject
    {
        // victoria_0.png, victoria_1.png y victoria_2.png: una imagen por opcion elegida
        private const string MENU_IMG = "victoria_";
        private int selectedMenuIndex = 0;
        public VictoryScreen()
        {
            selectedMenuIndex = 0;
            ShowSelectedOption();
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
                ShowSelectedOption();
            }
            if (InputManager.up)
            {
                selectedMenuIndex = (selectedMenuIndex - 1 + 3) % 3;
                ShowSelectedOption();
            }

            if (InputManager.enter)
            {
                switch (selectedMenuIndex)
                {
                    case 0: // Jugar de nuevo
                        ScreenManager.Reset(ScreenIndex.Game);
                        ScreenManager.Switch(ScreenIndex.Game);
                        break;
                    case 1: // Menu principal
                        ScreenManager.Switch(ScreenIndex.Title);
                        break;
                    case 2: // Salir
                        Application.Exit();
                        break;

                }
            }
        }
        public override void Render()
        {
            DrawMainBG();
        }

        // La textura se cambia solo cuando cambia la opcion, no en cada frame
        private void ShowSelectedOption()
        {
            textureHandler.UpdateTexture(Program.UI_DIR + MENU_IMG + selectedMenuIndex + ".png", this.Transform);
        }
    }
}

