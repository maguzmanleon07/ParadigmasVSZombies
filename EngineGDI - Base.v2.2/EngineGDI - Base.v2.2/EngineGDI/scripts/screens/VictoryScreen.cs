using EngineGDI;
using System;
using System.Windows.Forms;
namespace EngineGDI
{ 
    public class VictoryScreen : ScreenObject
    {
        private int selectedMenuIndex = 0;
        public VictoryScreen()
        {
            selectedMenuIndex = 0;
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
                        //if (gameInProgress)
                        //currentState = GameState.Playing;
                        //else
                        //StartNewGame();
                        break;
                    case 1:
                        //currentState = GameState.Options;
                        break;
                    case 2:
                        Application.Exit();
                        break;

                }
            }
        }
        public override void Render()
        {
            Engine.Draw(Program.UI_DIR + "menu_" + selectedMenuIndex + ".png", 0, 0);
        }
    }
}

