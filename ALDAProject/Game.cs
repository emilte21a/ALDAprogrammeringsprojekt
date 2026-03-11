global using Raylib_cs;

public class Game
{
    public const int CELL_SIZE = 64;


    Matrix matrix = new();

    public Game()
    {
        Init();
    }

    private void Init()
    {
        Raylib.InitWindow(720, 720, "ALDA");
    }

    public void Run()
    {
        while (!Raylib.WindowShouldClose())
        {
            Update();
            Draw();
        }
    }


    private void Update()
    {
        matrix.Update();

       
    }

    private void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.White);
        matrix.Draw();

        Raylib.EndDrawing();
    }
}