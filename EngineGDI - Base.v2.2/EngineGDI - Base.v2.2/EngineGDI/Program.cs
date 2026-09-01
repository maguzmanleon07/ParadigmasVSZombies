using System;
using System.Drawing;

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
        public static ZombieManager zombieManager = new ZombieManager();

        [STAThread]
        static void Main()
        {
            Engine.Initialize("PvZ", SCREEN_WIDTH, SCREEN_HEIGHT, false);

            startTime = DateTime.Now;
            lastFrameTime = 0;

            // Character = Cursor
            cursor = new Cursor("Texturas/test.png", 100, 100, 0.35f, 0.35f, 300);

            // Enemy = Zombies
            Zombie zombie1 = new Zombie();
            zombie1.Transform.Position.x = 450;
            zombie1.Transform.Position.y = 150;
            zombie1.Transform.Scale.x = 0.35f;
            zombie1.Transform.Scale.y = 0.35f;
            zombieManager.AddEnemy(zombie1);

            Zombie zombie2 = new Zombie();
            zombie2.Transform.Position.x = 700;
            zombie2.Transform.Position.y = 400;
            zombie2.Transform.Scale.x = 0.35f;
            zombie2.Transform.Scale.y = 0.35f;
            zombieManager.AddEnemy(zombie2);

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
            cursor.Update();
            zombieManager.UpdateAll();
        }

        static void Render()
        {
            cursor.Render();
            zombieManager.RenderAll();
        }
    }
}
