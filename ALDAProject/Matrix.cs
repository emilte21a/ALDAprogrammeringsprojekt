using System.Numerics;

class Matrix
{
    Cell[,] matrix = new Cell[10, 10];

    PriorityQueue<(int x, int y), int> priorityQueue = new PriorityQueue<(int x, int y), int>();

    private void CreateCells()
    {
        for (int x = 0; x < matrix.GetLength(0); x++)
        {
            for (int y = 0; y < matrix.GetLength(1); y++)
            {
                matrix[x, y] = new Cell(x * Game.CELL_SIZE, y * Game.CELL_SIZE, Random.Shared.Next(0, 30));
            }
        }
    }

    public Matrix()
    {
        CreateCells();
    }

    public void Update()
    {
        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            var cell = GetCellAt(WorldToCellCoordinates(Raylib.GetMousePosition()));
            if (cell != null)
            {
                if (!cell.IsSelected())
                    cell?.MarkSelected();
                else
                    cell?.MarkUnselected();
            }
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            ClearPath();
            var path = Dijkstra((0, 0), (9, 9));

            foreach (var p in path)
            {
                GetCellAt(p)?.SetPartOfPath();
            }
        }

    }

    public void Draw()
    {
        for (int x = 0; x < matrix.GetLength(0); x++)
        {
            for (int y = 0; y < matrix.GetLength(1); y++)
            {
                matrix[x, y].Draw();
                Raylib.DrawRectangleLinesEx(matrix[x, y].GetRectangle(), 1, Color.White);
            }
        }
    }

    public Cell? GetCellAt((int x, int y) pos)
    {
        if (pos.x >= matrix.GetLength(0) || pos.x < 0)
            return null;
        if (pos.y >= matrix.GetLength(1) || pos.y < 0)
            return null;
        return matrix[pos.x, pos.y];
    }

    public void ClearPath()
    {
        for (int x = 0; x < matrix.GetLength(0); x++)
        {
            for (int y = 0; y < matrix.GetLength(1); y++)
            {
                if (!matrix[x, y].IsSelected())
                    matrix[x, y].Reset();
            }
        }
    }

    public (int x, int y) WorldToCellCoordinates(Vector2 pos)
    {
        (int x, int y) convertedPos = ((int)MathF.Floor(pos.X / Game.CELL_SIZE), (int)MathF.Floor(pos.Y / Game.CELL_SIZE));
        return convertedPos;
    }

    /// <summary>
    /// Dikjstras algoritm. Den beräknar den kortaste vägen mellan två celler i en viktad graf, i detta fallet en 2D-matris med celler. 
    /// Algoritmen kollar varje cells kostnad och beräknar därmed den kortaste och billigaste vägen mellan start och target. 
    /// Algoritmen ignorerar även de celler som är markerade som "selected". De celler är alltså blockerade och kommer att hindra 
    /// algoritmen från att traversera den cellen under beräkningen.
    /// </summary>
    /// <param name="start"></param>
    /// Den position som algoritmen ska börja från. Positionen måste ligga innanför matrisen och får inte vara markerad som selected.
    /// <param name="target"></param>
    /// Den position som algoritmen har som mål att nå. Denna position måste även ligga innanför matrisen och får inte heller vara 
    /// markerad som selected
    /// <returns>
    /// En lista av koordinater, i detta fallet en tuple av int, som representerar den kortaste vägen från start till target-positionen.
    /// Listan innehåller både start och target-cellerna och i det fallet att ingen väg hittas returneras en tom lista.
    /// </returns>

    public List<(int x, int y)> Dijkstra((int x, int y) start, (int x, int y) target)
    {
        if (matrix[start.x, start.y].IsSelected())
            return [];

        if (matrix[target.x, target.y].IsSelected())
            return [];

        int width = matrix.GetLength(0);
        int height = matrix.GetLength(1);

        int[,] dist = new int[width, height];
        (int x, int y)[,] prev = new (int x, int y)[width, height];
        bool[,] visited = new bool[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                dist[x, y] = int.MaxValue;
                prev[x, y] = (-1, -1);
            }
        }

        dist[start.x, start.y] = 0;
        priorityQueue.Enqueue(start, 0);

        int[] dx = [1, -1, 0, 0];
        int[] dy = [0, 0, 1, -1];

        while (priorityQueue.Count > 0)
        {
            var current = priorityQueue.Dequeue();

            if (visited[current.x, current.y]) continue;

            visited[current.x, current.y] = true;

            if (current == target) break;

            for (int i = 0; i < 4; i++)
            {
                int nx = current.x + dx[i];
                int ny = current.y + dy[i];

                if (nx < 0 || nx >= width || ny < 0 || ny >= height) continue;

                if (matrix[nx, ny].IsSelected())
                    continue;

                int cost = matrix[nx, ny].GetCost();

                int newDist = dist[current.x, current.y] + cost;

                if (newDist < dist[nx, ny])
                {
                    dist[nx, ny] = newDist;
                    prev[nx, ny] = (current.x, current.y);
                    priorityQueue.Enqueue((nx, ny), newDist);
                }
            }
        }
        return ReconstructPath(prev, start, target);
    }

    public List<(int x, int y)> ReconstructPath((int x, int y)[,] prev, (int x, int y) start, (int x, int y) target)
    {
        List<(int x, int y)> path = [];

        var current = target;

        while (!current.Equals(start))
        {
            path.Add(current);

            var p = prev[current.x, current.y];

            if (p == (-1, -1))
                return [];

            current = p;
        }
        path.Add(start);
        path.Reverse();

        return path;
    }
}