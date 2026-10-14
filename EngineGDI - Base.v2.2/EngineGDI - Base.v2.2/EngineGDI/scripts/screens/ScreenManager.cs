using System;

public class ScreenManager
{
    private static readonly ScreenManager instance = new ScreenManager();

    public static ScreenManager Instance
    {
        get
        {
            return instance;
        }
    }
    private ScreenManager()
    {

    }
}
