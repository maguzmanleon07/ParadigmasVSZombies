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
        public static string PROJCTL_IMG_ALT = "Texturas/goop.png";
        public static string PLANT_IMG = "Texturas/Animations/Normal/base/frame_000.png";
        public static string PLANT2_IMG = "Texturas/Animations/Goop/base/frame_000.png";
        public static string UI_DIR = "Texturas/UI/";

        public static string DEBUG_SFX_A = "Sonido/debugA.mp3";
        public static string DEBUG_SFX_B = "Sonido/debugB.mp3";
        public static string DEBUG_SFX_C = "Sonido/debugC.mp3";

        [STAThread]
        static void Main()
        {
            Engine.Initialize("PvZ", SCREEN_WIDTH, SCREEN_HEIGHT, false);
            Console.WriteLine("Game Booting");

            startTime = DateTime.Now;
            lastFrameTime = 0;



            //ResetGame();

            while (Engine.IsWindowOpen)
            {
                Engine.UpdateWindow();

                float currentTime = (float)(DateTime.Now - startTime).TotalSeconds;
                deltaTime = currentTime - lastFrameTime;
                lastFrameTime = currentTime;


                //UPDATE
                InputManager.ReceiveInputs();
                ScreenManager.Instance.ActiveScreen.Update();

                //RENDER
                Engine.BeginFrame();
                if (showDebug)
                {
                    Engine.ClearDebug();
                }
                ScreenManager.Instance.ActiveScreen.Render();

                Engine.Window.Invalidate();
            }
        }
    }
}
