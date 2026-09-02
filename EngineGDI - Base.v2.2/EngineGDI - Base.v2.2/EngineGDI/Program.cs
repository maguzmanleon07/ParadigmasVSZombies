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

        public static Cursor cursor;
        public static Tablero tablero;
        public static ZombieManager zombieManager = new ZombieManager();

        [STAThread]
        static void Main()
        {
            Engine.Initialize("PvZ", SCREEN_WIDTH, SCREEN_HEIGHT, false);

            startTime = DateTime.Now;
            lastFrameTime = 0;

            // Character = Cursor
            cursor = new Cursor("Texturas/test.png", 100, 100, 0.35f, 0.35f, 300);

            //El fondo de la pantalla
            tablero = new Tablero(SCREEN_WIDTH/2,SCREEN_HEIGHT/2);
;
            // Enemy = Zombies
            zombieManager.AddEnemy(new Zombie(450,300));
            zombieManager.AddEnemy(new Zombie(700,400));
            zombieManager.AddEnemy(new Zombie(200, 600));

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
            if (Engine.IsKeyDown(Keys.Escape))
            {
                //cerrar programa
            }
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
