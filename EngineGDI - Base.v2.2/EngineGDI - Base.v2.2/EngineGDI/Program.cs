using System;
using System.Drawing;
using System.Windows.Forms;

namespace EngineGDI
{
    static class Program
    {
        public static float deltaTime;
        public static DateTime startTime;
        public static float lastFrameTime;

        public static bool showDebug = true;
        public static string currentMsg = "Sin colisiones";

        static int SCREEN_WIDTH = 1024;
        static int SCREEN_HEIGHT = 780;

        public static Vector2 ZOMBIE_SIZE = new Vector2(100,200);
        public static Vector2 CURSOR_SIZE = new Vector2(100,100);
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
            

            // el cursor se crea una vez y sus detalles se editan dentro de su constructor
            cursor = new Cursor();

            //El fondo de la pantalla
            tablero = new Tablero(SCREEN_WIDTH,SCREEN_HEIGHT, BG1_IMG);

            // los detalles individuales de los zombies aparte de posicion initial se edita en el constructor
            zombieManager.AddEnemy(new Zombie(new Vector2(450,400)));
            zombieManager.AddEnemy(new Zombie(new Vector2(550,400)));
            zombieManager.AddEnemy(new Zombie(new Vector2(650,400)));

            while (Engine.IsWindowOpen)
            {
                Engine.UpdateWindow();

                float currentTime = (float)(DateTime.Now - startTime).TotalSeconds;
                deltaTime = currentTime - lastFrameTime;
                lastFrameTime = currentTime;

                Update();
                Render();

                Engine.Clear(Color.Black);
                if (showDebug)
                {
                    Engine.ClearDebug();
                    Engine.DebugLog(currentMsg);
                }
                Engine.Window.Invalidate();
            }
        }

        static void Update()
        {
            currentMsg = "Sin colisiones";
            if (Engine.IsKeyDown(Keys.Escape)) Application.Exit();
            cursor.Update();
            zombieManager.UpdateAll();
        }

        static void Render()
        {
            tablero.Render();
            cursor.Render();
            zombieManager.RenderAll();
        }
    }
}
