using EngineGDI;
using System;
using System.Collections;
using System.Collections.Generic;

public class ScreenManager
{
    private static readonly ScreenManager instance = new ScreenManager();

    static private ScreenIndex currentScreen;
    static private List<ScreenObject> screenLists;
    public ScreenObject ActiveScreen
    {
        get { return screenLists[(int) currentScreen]; }
    }

    public static ScreenManager Instance
    {
        get
        {
            return instance;
        }
    }
    private ScreenManager()
    {
        screenLists = new List<ScreenObject>();
        screenLists.Add(new TitleScreen());     //0
        screenLists.Add(new GameScreen());      //1
        //screenLists.Add(new OptionScreen());    //2
        //screenLists.Add(new VictoryScreen());   //3
        //screenLists.Add(new DefeatScreen());    //4
        currentScreen = 0;
    }

    static public void Reset(ScreenIndex index)
    {
        switch (index)
        {
            case ScreenIndex.Title:
                screenLists[(int)index] = new TitleScreen();
                break;
            case ScreenIndex.Game:
                screenLists[(int)index] = new GameScreen();
                break;
            case ScreenIndex.Option:
                screenLists[(int)index] = new OptionScreen();
                break;
            case ScreenIndex.Victory:
                screenLists[(int)index] = new VictoryScreen();
                break;
            case ScreenIndex.Defeat:
                screenLists[(int)index] = new DefeatScreen();
                break;
        }
    }
    static public void Switch(ScreenIndex index)
    {
        currentScreen = index;
    }
}
public enum ScreenIndex
{
    Title,     // 0
    Game,       // 1
    Option,     // 2
    Victory,    // 3
    Defeat      // 4
}