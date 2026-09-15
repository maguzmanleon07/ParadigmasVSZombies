using System;
using System.Drawing;
using System.Windows.Forms;

namespace EngineGDI
{
    public enum GameState
    {
        Menu,
        Options,
        Playing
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

        static int SCREEN_WIDTH = 1024;
        static int SCREEN_HEIGHT = 780;

        public static Vector2 ZOMBIE_SIZE = new Vector2(100, 200);
        public static Vector2 CURSOR_SIZE = new Vector2(100, 100);
        public static Vector2 CURSOR_START_POS = new Vector2(100, 100);

        public static string CURSOR_IMG = "Texturas/DONOTDELETE.png";
        public static string BG1_IMG = "Texturas/lawn.png";
        public static string ZOMBIE_IMG = "Texturas/DONOTDELETE.png";

        public static Cursor cursor;
        public static Tablero tablero;
        public static ZombieManager zombieManager = new ZombieManager();

        [STAThread]
        static void Main()
        {
            Engine.Initialize("PvZ", SCREEN_WIDTH, SCREEN_HEIGHT, false);

            startTime = DateTime.Now;
            lastFrameTime = 0;

            cursor = new Cursor();
            tablero = new Tablero(SCREEN_WIDTH, SCREEN_HEIGHT, BG1_IMG);

            zombieManager.AddEnemy(new Zombie(new Vector2(450, 400)));
            zombieManager.AddEnemy(new Zombie(new Vector2(550, 400)));
            zombieManager.AddEnemy(new Zombie(new Vector2(650, 400)));

            while (Engine.IsWindowOpen)
            {
                Engine.UpdateWindow();

                float currentTime = (float)(DateTime.Now - startTime).TotalSeconds;
                deltaTime = currentTime - lastFrameTime;
                lastFrameTime = currentTime;

                Update();
                Render();

                // Aplicar brillo al color de fondo (usando la función auxiliar Clamp para .NET Framework 4.8)
                int r = (int)(0 * brightness);
                int g = (int)(0 * brightness);
                int b = (int)(0 * brightness);
                Engine.Clear(Color.FromArgb((int)Clamp(r, 0, 255), (int)Clamp(g, 0, 255), (int)Clamp(b, 0, 255)));

                if (showDebug)
                {
                    // Nota: Los logs del menú se limpian y dibujan dentro de Render() para cada estado.
                }
                Engine.Window.Invalidate();
            }
        }

        // Función auxiliar Clamp compatible con .NET Framework 4.8
        public static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        static void Update()
        {
            // Salir del juego o retroceder con Escape o Backspace
            if (Engine.IsKeyDown(Keys.Escape) || Engine.IsKeyPressed(Keys.Back))
            {
                if (currentState == GameState.Options)
                    currentState = GameState.Menu;
                else if (currentState == GameState.Playing)
                    currentState = GameState.Menu;
                else if (currentState == GameState.Menu && Engine.IsKeyPressed(Keys.Back))
                {
                    // Si estás en el menú principal y presionas Backspace, puedes salir opcionalmente
                    // Application.Exit();
                }
                else if (Engine.IsKeyDown(Keys.Escape))
                {
                    Application.Exit();
                }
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
                        currentState = GameState.Playing;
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
                currentMsg = "Sin colisiones";
                cursor.Update();
                zombieManager.UpdateAll();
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
                tablero.Render();
                Engine.DebugLog("=== MENU PRINCIPAL ===");
                Engine.DebugLog(selectedMenuIndex == 0 ? "> [ JUGAR ]" : "  Jugar");
                Engine.DebugLog(selectedMenuIndex == 1 ? "> [ OPCIONES ]" : "  Opciones");
                Engine.DebugLog(selectedMenuIndex == 2 ? "> [ SALIR ]" : "  Salir");
                Engine.DebugLog("Usa W/S o Flechas para navegar, ENTER para seleccionar.");
            }
            else if (currentState == GameState.Options)
            {
                tablero.Render();
                Engine.DebugLog("=== MENU OPCIONES ===");
                Engine.DebugLog($"Brillo actual: {(int)(brightness * 100)}%");
                Engine.DebugLog("Usa A/D o Flechas Izq/Der para ajustar el brillo.");
                Engine.DebugLog("Presiona ESC o BACKSPACE para volver al Menú Principal.");
            }
            else if (currentState == GameState.Playing)
            {
                tablero.Render();
                cursor.Render();
                zombieManager.RenderAll();

                if (showDebug)
                {
                    Engine.DebugLog(currentMsg);
                }
            }
        }
    }
}