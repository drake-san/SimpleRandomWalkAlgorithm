namespace SimpleRandomWalkAlgorithm
{
    internal struct Vector2Int
    {
        private readonly int x;
        private readonly int y;

        #region CARDINAL_POINTS

        public static Vector2Int UP
        {
            get
            {
                return new Vector2Int(0, 1);
            }
        }

        public static Vector2Int DOWN
        {
            get
            {
                return new Vector2Int(0, -1);
            }
        }

        public static Vector2Int LEFT
        {
            get
            {
                return new Vector2Int(-1, 0);
            }
        }

        public static Vector2Int RIGHT
        {
            get
            {
                return new Vector2Int(1, 0);
            }
        }

        #endregion CARDINAL_POINTS

        #region CONSTRUCTORS

        public Vector2Int()
        {
            x = 0;
            y = 0;
        }

        public Vector2Int(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        #endregion CONSTRUCTORS

        public override string ToString()
        {
            return $"({x},{y})";
        }

        public static Vector2Int operator +(Vector2Int A, Vector2Int B)
        {
            int x = A.x + B.x;
            int y = A.y + B.y;

            return new Vector2Int(x, y);
        }
    }
}