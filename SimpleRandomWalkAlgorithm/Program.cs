namespace SimpleRandomWalkAlgorithm
{
    internal class Program
    {
        private static Vector2Int startingPosition = new Vector2Int();

        private static RandomWalkParams island = new RandomWalkParams(5, 10, false);
        private static RandomWalkParams bigTerrain = new RandomWalkParams(100, 100, true);

        private static void Main(string[] args)
        {
            RunProceduralGeneration();
        }

        private static void RunProceduralGeneration()
        {
            HashSet<Vector2Int> paths = RunWalkAlgorithm(island);

            foreach (Vector2Int position in paths)
                Console.WriteLine(position);
        }

        private static HashSet<Vector2Int> RunWalkAlgorithm(RandomWalkParams param)
        {
            Vector2Int currentPosition = startingPosition;
            HashSet<Vector2Int> positions = new HashSet<Vector2Int>();

            for (int i = 0; i < param.iterations; i++)
            {
                HashSet<Vector2Int> paths = Algorithm.SimpleRandomWalk(currentPosition, param.steps);
                positions.UnionWith(paths);

                if (param.startRandomlyEachIteration)
                    currentPosition = positions.ElementAt(new Random().Next(0, positions.Count));
            }

            return positions;
        }
    }
}