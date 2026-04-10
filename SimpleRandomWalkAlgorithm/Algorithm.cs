namespace SimpleRandomWalkAlgorithm
{
    internal static class Algorithm
    {
        public static HashSet<Vector2Int> SimpleRandomWalk(Vector2Int startingPosition, int steps)
        {
            HashSet<Vector2Int> path = new HashSet<Vector2Int>();
            path.Add(startingPosition);

            Vector2Int previousPosition = startingPosition;

            for (int i = 0; i < steps; i++)
            {
                Vector2Int currentPosition = previousPosition + Direction2D.GetRandomDirection();
                path.Add(currentPosition);

                previousPosition = currentPosition;
            }

            return path;
        }
    }
}