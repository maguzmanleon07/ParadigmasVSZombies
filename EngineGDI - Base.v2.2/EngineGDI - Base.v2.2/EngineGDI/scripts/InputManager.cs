using EngineGDI;
using System;
using System.Windows.Forms;

public class InputManager
{
    private static readonly InputManager instance = new InputManager();

    public static bool exitMenu;
    private static Keys[] exitMenuKeys = { Keys.Back, Keys.Escape };
    public static bool up;
    private static Keys[] upKeys = { Keys.W, Keys.Up };
    public static bool left;
    private static Keys[] leftKeys = { Keys.A, Keys.Left };
    public static bool down;
    private static Keys[] downKeys = { Keys.S, Keys.Down };
    public static bool right;
    private static Keys[] rightKeys = { Keys.D, Keys.Right };
    public static bool enter;
    private static Keys[] enterKeys = { Keys.Space, Keys.Enter };
    public static bool changePlant;

    public static InputManager Instance
    {
        get
        {
            return instance;
        }
    }
    private InputManager()
    {
        
    }
    public static void ReceiveInputs()
    {
        //clear all inputs
        exitMenu = false;
        up = false;
        left = false;
        down = false;
        right = false;
        enter = false;
        changePlant = Engine.IsRightClickPressed();
        //Check all keys
        foreach (var key in exitMenuKeys) 
            if (Engine.IsKeyPressed(key))
            {
                exitMenu = true;
                break;
            }
        foreach (var key in upKeys)
            if (Engine.IsKeyPressed(key))
            {
                up = true;
                break;
            }
        foreach (var key in leftKeys)
            if (Engine.IsKeyPressed(key))
            {
                left = true;
                break;
            }
        foreach (var key in downKeys)
            if (Engine.IsKeyPressed(key))
            {
                down = true;
                break;
            }
        foreach (var key in rightKeys)
            if (Engine.IsKeyPressed(key))
            {
                right = true;
                break;
            }
        foreach (var key in rightKeys)
            if (Engine.IsKeyPressed(key))
            {
                right = true;
                break;
            }
        foreach (var key in enterKeys)
            if (Engine.IsKeyPressed(key))
            {
                enter = true;
                break;
            }
    }
}
