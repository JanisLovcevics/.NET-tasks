using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

class Scene
{
    static void Main()
    {
        InitWindow(800, 600, "Window");
        SetTargetFPS(60);

        while(!WindowShouldClose())
        {
            float deltaTime = GetFrameTime();
        }

        CloseWindow();
    }
}