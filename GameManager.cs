using System.Numerics;
using nkast.Aether.Physics2D.Dynamics;
using Raylib_cs;
using static Raylib_cs.Raylib;

class GameManager
{
    static void Main()
    {
        InitWindow(800, 600, "Game");
        SetTargetFPS(60);

        IRenderer renderer = new RaylibRenderer();
        var scene = new Scene(gravityY: 9.81f);
        
        var floor = scene.CreateGameObject("Floor");
        var floorTransform = floor.AddComponent<Transform>();
        floorTransform.Position = new Vector2(6.25f, 7.5f);
        floorTransform.Rotation = 0.18f;

        var floorRB = floor.AddComponent<RigidBody2D>();
        floorRB.BodyType = BodyType.Static;
        floorRB.SetBox(8f, 0.4f);

        var floorVisual = floor.AddComponent<BoxRenderer>();
        floorVisual.Width = 8f;
        floorVisual.Height = 0.4f;
        floorVisual.Color = Color.DarkGray;

        while(!WindowShouldClose())
        {
            float dt = GetFrameTime();
            scene.Update(dt);

            renderer.BeginFrame();
                scene.Render(renderer);
            renderer.EndFrame();
        }

        CloseWindow();
    }
}