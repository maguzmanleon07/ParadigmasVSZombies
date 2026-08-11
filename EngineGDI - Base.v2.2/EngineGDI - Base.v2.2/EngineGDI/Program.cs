using System;
using System.Collections.Generic;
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

        public static Character pacman;
        public static List<Character> lCharacters = new List<Character>();

        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Engine.Initialize("PvZ", SCREEN_WIDTH, SCREEN_HEIGHT, false);

            startTime = DateTime.Now;

            pacman = new Character("Texturas/test.png", SCREEN_WIDTH/2, SCREEN_HEIGHT/2,1,1,1);

            for (int i=0; i<5; i++)
            {
                lCharacters.Add(new Character("Texturas/DONOTDELETE.png", i*10, i*5, i, i, 50));
            }

            while (Engine.IsWindowOpen)
            {
                #region Engine Window Control
                Engine.UpdateWindow();
                #endregion

                var currentTime = (float)(DateTime.Now - startTime).TotalSeconds;
                deltaTime = currentTime;
                lastFrameTime = currentTime;

                currentMsg = deltaTime.ToString();

                if (Engine.IsKeyDown(Keys.A))
                {
                    pacman.posx -= pacman.speed * deltaTime;
                }
                if (Engine.IsKeyDown(Keys.D))
                {
                    pacman.posx += pacman.speed * deltaTime;
                }
                if (Engine.IsKeyDown(Keys.W))
                {
                    pacman.posy -= pacman.speed * deltaTime;
                }
                if (Engine.IsKeyDown(Keys.S))
                {
                    pacman.posy += pacman.speed * deltaTime;
                }



                Render();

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
        static void Update()
        {

        }

        static void Render()
        {
            for (int i = 0; i < 5; i++)
            {
                Engine.Draw(lCharacters[i].texture, lCharacters[i].posx, lCharacters[i].posy, lCharacters[i].scx, lCharacters[i].scy, 0, 0, 0);
            }
               }
    }
}
