using EngineGDI;
using System;
using System.Windows.Forms;
namespace EngineGDI
{ 
    public class OptionScreen : ScreenObject
    {
        private int selectedMenuIndex = 0;
        public OptionScreen()
        {
            selectedMenuIndex = 0;
        }

        public override void Update()
        {
            if (InputManager.exitMenu)
            {
                ScreenManager.Switch(ScreenIndex.Title);
            }
        }
        public override void Render()
        {
            Engine.Draw("Texturas/ALSONOTDELETE.png", 0, 0);
        }
    }
}

