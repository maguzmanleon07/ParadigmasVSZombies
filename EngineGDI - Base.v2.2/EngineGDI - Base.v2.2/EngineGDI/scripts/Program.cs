using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq.Expressions;
using System.Windows.Forms;

namespace EngineGDI
{
    static class Program
    {
        public static float deltaTime;
        public static DateTime startTime;
        public static float lastFrameTime;

        public static bool showDebug = true;
        public static string currentMsg = "";

        public static int selectedResultIndex = 0; 
        public static float resultTimer = 0f;    
        const float RESULT_INPUT_DELAY = 0.6f;  

        // Estado de la partida
        public static bool gameInProgress = false;  // hay una partida empezada (para "Jugar" desde el menú)
        public static float playTime = 0f;          // segundos jugados en la partida actual

        public static int SCREEN_WIDTH = 1024;
        public static int SCREEN_HEIGHT = 780;

        public static Vector2 ZOMBIE_SIZE = new Vector2(100, 200);
        public static Vector2 PLANT_SIZE = new Vector2(100, 100);
        public static Vector2 PROJCTL_SIZE = new Vector2(50, 50);
        public static Vector2 CURSOR_SIZE = new Vector2(100, 100);
        public static Vector2 CURSOR_START_POS = new Vector2(100, 100);

        public static string CURSOR_IMG = "Texturas/cursor.png";
        public static string BG1_IMG = "Texturas/lawn.png";
        public static string ZOMBIE_IMG = "Texturas/DONOTDELETE.png";
        public static string PROJCTL_IMG = "Texturas/projectile.png";
        public static string PLANT_IMG = "Texturas/test.png";
        public static string UI_DIR = "Texturas/UI/";

        //public static string DEBUG_SFX_A = "Sonido/debugA.mp3";
        //public static string DEBUG_SFX_B = "Sonido/debugB.mp3";
        //public static string DEBUG_SFX_C = "Sonido/debugC.mp3";

        public static ZombieManager zombieManager = new ZombieManager();

        [STAThread]
        static void Main()
        {
            Engine.Initialize("PvZ", SCREEN_WIDTH, SCREEN_HEIGHT, false);

            startTime = DateTime.Now;
            lastFrameTime = 0;

            

            //ResetGame();

            while (Engine.IsWindowOpen)
            {
                Engine.UpdateWindow();

                float currentTime = (float)(DateTime.Now - startTime).TotalSeconds;
                deltaTime = currentTime - lastFrameTime;
                lastFrameTime = currentTime;

                Update();
                Render();

                if (showDebug)
                {
                }

                Engine.Window.Invalidate();
            }
        }

        static void ResetGame()
        {
            GameManager.cursor = new Cursor();

            zombieManager = new ZombieManager();

            playTime = 0f;
        }

        static void StartNewGame()
        {
            ResetGame();
            gameInProgress = true;
            currentState = GameState.Playing;
        }


        public static void Win()
        {
            EndGame(GameState.Victory);
        }

        public static void Lose()
        {
            EndGame(GameState.Defeat);
        }
        /*
        static void EndGame(GameState result)
        {
            if (currentState != GameState.Playing)
                return;

            gameInProgress = false;
            selectedResultIndex = 0;
            resultTimer = 0f;
            currentState = result;
        }
      */
        static void Update()
        {
            InputManager.ReceiveInputs();
            ScreenManager.Instance.ActiveScreen.Update();
            /*
            else if (currentState == GameState.Playing)
            {
                playTime += deltaTime;

                GameManager.cursor.Update();
                PlantManager.UpdateAll();
                zombieManager.UpdateAll();


                if (showDebug)
                {

                    if (Engine.IsKeyPressed(Keys.F1)) Win();
                    if (Engine.IsKeyPressed(Keys.F2)) Lose();
                }
            }
            else if (currentState == GameState.Victory || currentState == GameState.Defeat)
            {
                if (Engine.IsKeyPressed(Keys.Down) || Engine.IsKeyPressed(Keys.S))
                {
                    selectedResultIndex = (selectedResultIndex + 1) % 3;
                }
                if (Engine.IsKeyPressed(Keys.Up) || Engine.IsKeyPressed(Keys.W))
                {
                    selectedResultIndex = (selectedResultIndex - 1 + 3) % 3;
                }

                if (Engine.IsKeyPressed(Keys.Enter) || Engine.IsKeyPressed(Keys.Space))
                {
                    if (selectedResultIndex == 0)
                        StartNewGame();
                    else if (selectedResultIndex == 1)
                        currentState = GameState.Menu;
                    else if (selectedResultIndex == 2)
                        Application.Exit();
                }
            }*/
        }

        static void Render()
        {
            if (showDebug)
            {
                Engine.ClearDebug();
            }
            screens[(int)currentState].Render();
            /*
            else if (currentState == GameState.Options)
            {
                //GameManager.board.Render();
                Engine.DebugLog("=== MENU OPCIONES ===");
                //Engine.DebugLog($"Brillo actual: {(int)(brightness * 100)}%");
                //Engine.DebugLog("Usa A/D o Flechas Izq/Der para ajustar el brillo.");
                Engine.DebugLog("Presiona ESC o BACKSPACE para volver al Menú Principal.");
            }
            else if (currentState == GameState.Playing)
            {
                GameManager.board.Render();
                PlantManager.RenderAll();
                GameManager.cursor.Render();
                zombieManager.RenderAll();

                if (showDebug)
                {
                    //Engine.DebugLog(currentMsg);
                    //Engine.DebugLog("[Debug] F1: victoria   F2: derrota");
                }
            }
            else if (currentState == GameState.Victory)
            {
                RenderResultScreen("victoria");
            }
            else if (currentState == GameState.Defeat)
            {
                RenderResultScreen("derrota");
            }
            */
        }

        static void RenderResultScreen(string name)
        {
            // Durante el retraso inicial se muestra la pantalla sin botones
            if (resultTimer < RESULT_INPUT_DELAY)
                Engine.Draw(UI_DIR + name + ".png", 0, 0);
            else
                Engine.Draw(UI_DIR + name + "_" + selectedResultIndex + ".png", 0, 0);
        }
    }
}
