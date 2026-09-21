using System;
using System.Drawing;
using System.Windows.Forms;

namespace EngineGDI
{
    public enum GameState
    {
        Menu,
        Options,
        Playing,
        Victory,
        Defeat
    }

    static class Program
    {
        public static float deltaTime;
        public static DateTime startTime;
        public static float lastFrameTime;

        public static bool showDebug = true;
        public static string currentMsg = "Sin colisiones";

        // Variables de Estado y Menú (Declaradas una sola vez)
        public static GameState currentState = GameState.Menu;
        public static int selectedMenuIndex = 0; // 0: Jugar, 1: Opciones, 2: Salir
        public static float brightness = 1.0f;     // Control de brillo

 
        public static int selectedResultIndex = 0; 
        public static float resultTimer = 0f;    
        const float RESULT_INPUT_DELAY = 0.6f;  

        // Estado de la partida
        public static bool gameInProgress = false;  // hay una partida empezada (para "Jugar" desde el menú)
        public static float playTime = 0f;          // segundos jugados en la partida actual

        static int SCREEN_WIDTH = 1024;
        static int SCREEN_HEIGHT = 780;

        public static Vector2 ZOMBIE_SIZE = new Vector2(100, 200);
        public static Vector2 PLANT_SIZE = new Vector2(100, 100);
        public static Vector2 PROJCTL_SIZE = new Vector2(50, 50);
        public static Vector2 CURSOR_SIZE = new Vector2(100, 100);
        public static Vector2 CURSOR_START_POS = new Vector2(100, 100);

        public static string CURSOR_IMG = "Texturas/DONOTDELETE.png";
        public static string BG1_IMG = "Texturas/lawn.png";
        public static string ZOMBIE_IMG = "Texturas/DONOTDELETE.png";
        public static string PROJCTL_IMG = "Texturas/DONOTDELETE.png";
        public static string PLANT_IMG = "Texturas/test.png";

        public static Cursor cursor;
        public static Board board;
        public static Plant plant;
        public static ZombieManager zombieManager = new ZombieManager();

        [STAThread]
        static void Main()
        {
            Engine.Initialize("PvZ", SCREEN_WIDTH, SCREEN_HEIGHT, false);

            startTime = DateTime.Now;
            lastFrameTime = 0;

            board = new Board(SCREEN_WIDTH, SCREEN_HEIGHT, BG1_IMG);
            ResetGame();

            while (Engine.IsWindowOpen)
            {
                Engine.UpdateWindow();

                float currentTime = (float)(DateTime.Now - startTime).TotalSeconds;
                deltaTime = currentTime - lastFrameTime;
                lastFrameTime = currentTime;

                // Limpiar la pantalla ANTES de dibujar
                int r = (int)(0 * brightness);
                int g = (int)(0 * brightness);
                int b = (int)(0 * brightness);

                Engine.Clear(Color.FromArgb(
                    (int)Clamp(r, 0, 255),
                    (int)Clamp(g, 0, 255),
                    (int)Clamp(b, 0, 255)
                ));

                Update();
                Render();

                if (showDebug)
                {
                }

                Engine.Window.Invalidate();
            }
        }

        public static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        static void ResetGame()
        {
            cursor = new Cursor();

            plant = new Plant(1, 1);

            zombieManager = new ZombieManager();
            zombieManager.AddEnemy(new Zombie(new Vector2(450, 400)));
            zombieManager.AddEnemy(new Zombie(new Vector2(550, 400)));
            zombieManager.AddEnemy(new Zombie(new Vector2(650, 400)));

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

        static void EndGame(GameState result)
        {
            if (currentState != GameState.Playing)
                return;

            gameInProgress = false;
            selectedResultIndex = 0;
            resultTimer = 0f;
            currentState = result;
        }
      
        static void ConsumeKeys(params Keys[] keys)
        {
            foreach (Keys key in keys)
                Engine.IsKeyPressed(key);
        }
        static void Update()
        {
            if (currentState == GameState.Victory || currentState == GameState.Defeat)
            {
                resultTimer += deltaTime;
                if (resultTimer < RESULT_INPUT_DELAY)
                {
                    ConsumeKeys(Keys.Escape, Keys.Back, Keys.Enter, Keys.Space,
                                Keys.W, Keys.S, Keys.Up, Keys.Down);
                    return;
                }
            }

           
            bool escape = Engine.IsKeyPressed(Keys.Escape);
            bool backspace = Engine.IsKeyPressed(Keys.Back);
            if (escape || backspace)
            {
                if (currentState == GameState.Menu)
                {
                    if (escape)
                        Application.Exit();
                }
                else
                {
                    currentState = GameState.Menu;
                }
                return;
            }

            if (currentState == GameState.Menu)
            {
                if (Engine.IsKeyPressed(Keys.Down) || Engine.IsKeyPressed(Keys.S))
                {
                    selectedMenuIndex = (selectedMenuIndex + 1) % 3;
                }
                if (Engine.IsKeyPressed(Keys.Up) || Engine.IsKeyPressed(Keys.W))
                {
                    selectedMenuIndex = (selectedMenuIndex - 1 + 3) % 3;
                }

                if (Engine.IsKeyPressed(Keys.Enter) || Engine.IsKeyPressed(Keys.Space))
                {
                    if (selectedMenuIndex == 0)
                    {
                        if (gameInProgress)
                            currentState = GameState.Playing;
                        else
                            StartNewGame();
                    }
                    else if (selectedMenuIndex == 1)
                        currentState = GameState.Options;
                    else if (selectedMenuIndex == 2)
                        Application.Exit();
                }
            }
            else if (currentState == GameState.Options)
            {
                if (Engine.IsKeyPressed(Keys.Left) || Engine.IsKeyPressed(Keys.A))
                {
                    brightness = Math.Max(0.2f, brightness - 0.1f);
                }
                if (Engine.IsKeyPressed(Keys.Right) || Engine.IsKeyPressed(Keys.D))
                {
                    brightness = Math.Min(2.0f, brightness + 0.1f);
                }
            }
            else if (currentState == GameState.Playing)
            {
                playTime += deltaTime;

                currentMsg = "Sin colisiones";
                cursor.Update();
                plant.Update();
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
            }
        }

        static void Render()
        {
            if (showDebug)
            {
                Engine.ClearDebug();
            }

            if (currentState == GameState.Menu)
            {
                board.Render();
                Engine.DebugLog("=== MENU PRINCIPAL ===");
                Engine.DebugLog(selectedMenuIndex == 0 ? "> [ JUGAR ]" : "  Jugar");
                Engine.DebugLog(selectedMenuIndex == 1 ? "> [ OPCIONES ]" : "  Opciones");
                Engine.DebugLog(selectedMenuIndex == 2 ? "> [ SALIR ]" : "  Salir");
                Engine.DebugLog("Usa W/S o Flechas para navegar, ENTER para seleccionar.");
            }
            else if (currentState == GameState.Options)
            {
                board.Render();
                Engine.DebugLog("=== MENU OPCIONES ===");
                Engine.DebugLog($"Brillo actual: {(int)(brightness * 100)}%");
                Engine.DebugLog("Usa A/D o Flechas Izq/Der para ajustar el brillo.");
                Engine.DebugLog("Presiona ESC o BACKSPACE para volver al Menú Principal.");
            }
            else if (currentState == GameState.Playing)
            {
                board.Render();
                plant.Render();
                cursor.Render();
                zombieManager.RenderAll();

                if (showDebug)
                {
                    Engine.DebugLog(currentMsg);
                    Engine.DebugLog("[Debug] F1: victoria   F2: derrota");
                }
            }
            else if (currentState == GameState.Victory)
            {
                board.Render();
                Engine.DebugLog("=== ¡VICTORIA! ===");
                Engine.DebugLog("¡Ganaste la partida!");
                Engine.DebugLog("");
                RenderResultOptions();
            }
            else if (currentState == GameState.Defeat)
            {
                board.Render();
                Engine.DebugLog("=== DERROTA ===");
                Engine.DebugLog("Los zombies ganaron esta vez...");
                Engine.DebugLog("");
                RenderResultOptions();
            }
        }

        static void RenderResultOptions()
        {

            if (resultTimer < RESULT_INPUT_DELAY)
                return;

            Engine.DebugLog(selectedResultIndex == 0 ? "> [ JUGAR DE NUEVO ]" : "  Jugar de nuevo");
            Engine.DebugLog(selectedResultIndex == 1 ? "> [ MENU PRINCIPAL ]" : "  Menú principal");
            Engine.DebugLog(selectedResultIndex == 2 ? "> [ SALIR ]" : "  Salir");
            Engine.DebugLog("Usa W/S o Flechas para navegar, ENTER para seleccionar.");
        }
    }
}
