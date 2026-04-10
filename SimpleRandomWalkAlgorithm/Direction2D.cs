namespace SimpleRandomWalkAlgorithm
{
    internal static class Direction2D
    {
        private static List<Vector2Int> directions = new List<Vector2Int>()
        {
            Vector2Int.UP,
            Vector2Int.DOWN,
            Vector2Int.LEFT,
            Vector2Int.RIGHT,
        };

        public static Vector2Int GetRandomDirection()
        {
            return directions[new Random().Next(0, directions.Count)];
        }
    }
}