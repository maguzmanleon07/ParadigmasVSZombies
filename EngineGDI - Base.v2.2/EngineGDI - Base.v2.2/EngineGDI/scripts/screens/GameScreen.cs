using EngineGDI;
using System;
using System.Windows.Forms;
namespace EngineGDI
{ 
    public class GameScreen : ScreenObject
    {
        public static float playTime = 0f;
        public GameScreen()
        {
            playTime = 0f;
        }

        public override void Update()
        {
            playTime += Program.deltaTime;
            if (InputManager.exitMenu)
            {
                ScreenManager.Switch(ScreenIndex.Title);
            }

            GameManager.cursor.Update();
            PlantManager.UpdateAll();
            ZombieManager.UpdateAll();


            if (Program.showDebug)
            {

                if (Engine.IsKeyPressed(Keys.F1)) EndGame(true);
                if (Engine.IsKeyPressed(Keys.F2)) EndGame(false);
            }
        }
        public override void Render()
        {
            textureHandler.UpdateTexture(Program.BG1_IMG, this.Transform);
            DrawMainBG();
            GameManager.board.Render();
            PlantManager.RenderAll();
            GameManager.cursor.Render();
            ZombieManager.RenderAll();
        }

        static void EndGame(bool wonGame)
        {
            /*if (currentState != GameState.Playing)
                return;

            gameInProgress = false;
            selectedResultIndex = 0;
            resultTimer = 0f;
            currentState = result;*/
        }
    }
}

