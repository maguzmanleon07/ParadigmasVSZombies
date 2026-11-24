using EngineGDI;
using System;
using System.Drawing;
using System.Windows.Forms;
namespace EngineGDI
{ 
    public class GameScreen : ScreenObject
    {
        public static float playTime = 0f;
        public GameScreen()
        {
            playTime = 0f;
            // Los managers son estaticos: sin esto, una partida nueva
            // arrancaria con las plantas y los zombies de la anterior
            GameManager.Reset();
            PlantManager.Reset();
            ProjectileManager.Reset();
            ZombieManager.Reset();
        }

        public override void Update()
        {
            playTime += Program.deltaTime;
            if (InputManager.exitMenu)
            {
                ScreenManager.Switch(ScreenIndex.Title);
            }

            GameManager.cursor.Update();
            PlantManager.UpdateAll();
            ProjectileManager.UpdateAll();
            ZombieManager.UpdateAll();


            if (Program.showDebug)
            {

                if (Engine.IsKeyPressed(Keys.F1)) EndGame(true);
                if (Engine.IsKeyPressed(Keys.F2)) EndGame(false);
            }
        }
        public override void Render()
        {
            textureHandler.UpdateTexture(Program.BG1_IMG, this.Transform);
            DrawMainBG();
            // Los disparos van antes que las plantas, para que salgan "de adentro" de la planta
            ProjectileManager.RenderAll();
            PlantManager.RenderAll();
            GameManager.cursor.Render();
            ZombieManager.RenderAll();
            RenderHud();
        }

        // La UI de la partida: zombies eliminados sobre el total que hay que eliminar para ganar
        private void RenderHud()
        {
            string kills = "Zombies eliminados: " + ZombieManager.ZombiesKilled + "/" + ZombieManager.TotalZombies;
            Engine.DrawText(kills, Program.SCREEN_WIDTH / 2, 12, 18, Color.White, true, Color.FromArgb(160, 0, 0, 0));
        }

        // Se puede llamar desde cualquier clase (ZombieManager la usa al ganar o perder)
        public static void EndGame(bool wonGame)
        {
            ScreenIndex result = wonGame ? ScreenIndex.Victory : ScreenIndex.Defeat;
            ScreenManager.Reset(result);
            ScreenManager.Switch(result);
        }
    }
}

