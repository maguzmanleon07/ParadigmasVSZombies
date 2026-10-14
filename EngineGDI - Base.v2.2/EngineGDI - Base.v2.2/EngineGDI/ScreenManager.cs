using System;
using System.Collections.Generic;

namespace EngineGDI
{

    public enum GameState
    {
        Menu = 0,
        Options = 1,
        Playing = 2,
        Victory = 3,
        Defeat = 4
    }
    public class ScreenManager
    {
        private static readonly ScreenManager instance = new ScreenManager();

        private static GameState currentState = GameState.Menu;
        public GameState GameState { get { return currentState; } }

        private int test = 5;
        public int Test { get { return test; } }

        private static List<ScreenObject> screens = new List<ScreenObject>();
        public ScreenObject ActiveScreen { get { return screens[(int)currentState]; } }

        public static ScreenManager Instance
        {
            get
            {
                return instance;
            }
        }
        private ScreenManager()
        {
            screens.Add(new TitleScreen()); //index 0
            screens.Add(new OptionScreen()); //index 1
            screens.Add(new GameScreen()); //index 2
            screens.Add(new VictoryScreen()); //index 3
            screens.Add(new DefeatScreen()); //index 4
        }
    }
}
