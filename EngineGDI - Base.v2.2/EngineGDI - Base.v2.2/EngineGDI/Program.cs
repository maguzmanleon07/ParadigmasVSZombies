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

            for (int i=0; i<3; i++)
            {
                lCharacters.Add(new Character("Texturas/DONOTDELETE.png", i* 25, i*200, 1, 1, i+0.5f));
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
                    pacman.Posx -= pacman.Speed * deltaTime;
                }
                if (Engine.IsKeyDown(Keys.D))
                {
                    pacman.Posx += pacman.Speed * deltaTime;
                }
                if (Engine.IsKeyDown(Keys.W))
                {
                    pacman.Posy -= pacman.Speed * deltaTime;
                }
                if (Engine.IsKeyDown(Keys.S))
                {
                    pacman.Posy += pacman.Speed * deltaTime;
                }

                for (int i = 0; i < 3; i++)
                {
                    lCharacters[i].Posx += lCharacters[i].Speed * deltaTime;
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
        static void Render()
        {
            for (int i = 0; i < lCharacters.Count; i++)
            {
                Engine.Draw(lCharacters[i].Texture, lCharacters[i].Posx, lCharacters[i].Posy, lCharacters[i].Scx, lCharacters[i].Scy, 0, 0, 0);
            }

            Engine.Draw(pacman.Texture, pacman.Posx, pacman.Posy, pacman.Scx, pacman.Scy, 0, 0, 0);
        }
    }
}
