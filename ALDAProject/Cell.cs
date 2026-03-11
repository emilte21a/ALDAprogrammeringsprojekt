
public class Cell
{
    Rectangle rectangle;
    private bool selected = false;
    private int cost { get; set; }
    private Color color = Color.Black;
    public Cell(float x, float y, int cost)
    {
        rectangle = new(x, y, Game.CELL_SIZE, Game.CELL_SIZE);
        this.cost = cost;
    }

    public void Update()
    {

    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(rectangle, color);
        Raylib.DrawText($"{GetCost()}", (int)rectangle.X, (int)rectangle.Y, 20, Color.White);
    }

    public void Reset()
    {
        color = Color.Black;
    }

    public void SetPartOfPath()
    {
        color = Color.Lime;
    }

    public void MarkSelected()
    {
        selected = true;
        color = Color.Red;
        System.Console.WriteLine("SELECTED");
    }

    public void MarkUnselected()
    {
        selected = false;
        Reset();
        System.Console.WriteLine("UNSELECTED");
    }

    public bool IsSelected()
    {
        return selected;
    }

    public int GetCost()
    {
        return cost;
    }

    public Rectangle GetRectangle()
    {
        return rectangle;
    }
}