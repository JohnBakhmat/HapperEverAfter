using UnityEngine;

namespace Level {
    public class LevelGenerator : MonoBehaviour
    {
        [Range(0, 100)]
        [SerializeField]
        private int randomFillPercent;

        [Range(0, 100)]
        [SerializeField]
        private int width;

        [Range(0, 100)]
        [SerializeField]
        private int height;

        private int[,] level;

        public string seed;
        public bool useRandomSeed;

        void Start()
        {
            Generate();
        }


        void Update()
        {
            if (Input.GetKeyDown(KeyCode.O))
                Generate();
        }


        private void Generate()
        {
            level = new int[width, height];
            RandomFill();

            for (var i = 0; i < 50; i++)
            {
                SmoothMap();
            }
        }

        private void RandomFill()
        {
            if (useRandomSeed)
            {
                seed = Time.time.ToString();
            }
            var rng = new System.Random(seed.GetHashCode());

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (x <= 2 || x >= width - 2 || y <= 2 || y >= height - 2)
                    {
                        level[x, y] = 1;
                    }
                    level[x, y] = rng.Next(0, 100) < randomFillPercent ? 1 : 0;
                }
            }
        }


        void SmoothMap()
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var neighborWalls = GetSurroundingWallCount(x, y);
                    if (neighborWalls > 4)
                    {
                        level[x, y] = 1;
                    }
                    else if (neighborWalls < 4)
                    {
                        level[x, y] = 0;
                    }
                }
            }
        }

        int GetSurroundingWallCount(int gridX, int gridY)
        {
            var wallCount = 0;

            for (var nX = gridX - 1; nX <= gridX + 1; nX++)
            {
                for (var nY = gridY - 1; nY <= gridY + 1; nY++)
                {
                    if (nX >= 0 && nX < width && nY >= 0 && nY < height)
                    {
                        if (nX != gridX || nY != gridY)
                        {
                            wallCount += level[nX, nY];
                        }
                    }
                    else
                    {
                        wallCount++;
                    }
                }
            }

            return wallCount;
        }

        void OnDrawGizmos()
        {
            if (level == null) return;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Gizmos.color = (level[x, y] == 1) ? Color.black : Color.white;

                    var pos = new Vector3(-width / 2 + x + 0.5f, -height / 2 + y + 0.5f, 0);
                    Gizmos.DrawCube(pos, Vector3.one);
                }
            }
        }
    }
}
