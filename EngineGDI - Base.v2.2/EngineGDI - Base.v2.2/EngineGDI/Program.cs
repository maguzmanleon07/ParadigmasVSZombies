using System;
using System.Drawing;
using System.Windows.Forms;


namespace EngineGDI
{
    static class Program
    {
        #region DeltaTime
        public static float deltaTime;
        public static DateTime startTime;
        public static float lastFrameTime;
        #endregion


        // mostrar debug
        public static bool showDebug = true;
        public static string currentMsg = "";

        static int SCREEN_WIDTH = 1024;
        static int SCREEN_HEIGHT = 780;
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Engine.Initialize("PvZ", SCREEN_WIDTH, SCREEN_HEIGHT, false);

            float x = 0;
            float y = 0;
            float speed = 1;

            startTime = DateTime.Now;

            while (Engine.IsWindowOpen)
            {
                #region Engine Window Control
                Engine.UpdateWindow();
                #endregion

                var currentTime = (float)(DateTime.Now - startTime).TotalSeconds;
                deltaTime = currentTime;
                lastFrameTime = currentTime;

                currentMsg = deltaTime.ToString();

                if (Engine.IsKeyDown(Keys.D))
                {
                    x += speed*deltaTime;
                }
                if (Engine.IsKeyDown(Keys.A))
                {
                    x -= speed * deltaTime;
                }
                if (Engine.IsKeyDown(Keys.W))
                {
                    y += speed * deltaTime;
                }
                if (Engine.IsKeyDown(Keys.S))
                {
                    y -= speed * deltaTime;
                }

                Engine.Draw("Texturas/test.png", x, y, 1, 1, 0, 0, 0);



                #region Engine Window Control
                Engine.Clear(Color.Black);
                // mensajes de debug
                if (showDebug)
                {
                    Engine.ClearDebug();
                    Engine.DebugLog(currentMsg);

                }
                Engine.Window.Invalidate();
                #endregion
            }
        }
    }
}
