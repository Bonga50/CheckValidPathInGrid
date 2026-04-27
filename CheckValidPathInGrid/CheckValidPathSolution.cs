namespace CheckValidPathInGrid
{
    internal class CheckValidPathSolution
    {
        public bool HasValidPath(int[][] grid)
        {
            (int, int) current = (0, 0);
            HashSet<(int, int)> visited = new HashSet<(int, int)>();

            return Malzahar(current, (-1, -1), grid,visited);

        }

        public bool Malzahar((int, int) curr, (int, int) prev, int[][] grid, HashSet<(int,int)> visited)
        {
            if (curr.Item1 == grid.Length - 1 && curr.Item2 == grid[0].Length - 1)
            {
                return true;
            }
            visited.Add(curr);
            bool connectsBackwards = false;
            bool connectsForwards = false;

            bool isValid = false;

            switch (grid[curr.Item1][curr.Item2])
            {
                case 1:
                    if (curr.Item2 > 0)
                        connectsBackwards = grid[curr.Item1][curr.Item2 - 1] == 4 || grid[curr.Item1][curr.Item2 - 1] == 6 || grid[curr.Item1][curr.Item2 - 1] == 1;
                    if (curr.Item2 < grid[0].Length - 1)
                        connectsForwards = grid[curr.Item1][curr.Item2 + 1] == 1 || grid[curr.Item1][curr.Item2 + 1] == 3 || grid[curr.Item1][curr.Item2 + 1] == 5;

                    if ((curr.Item1, curr.Item2 - 1) != prev && connectsBackwards && !visited.Contains((curr.Item1, curr.Item2 - 1)))
                        isValid = Malzahar((curr.Item1, curr.Item2 - 1), curr, grid, visited);
                    if (isValid)
                        break;
                    if ((curr.Item1, curr.Item2 + 1) != prev && connectsForwards && !visited.Contains((curr.Item1, curr.Item2 + 1)))
                        isValid = Malzahar((curr.Item1, curr.Item2 + 1), curr, grid, visited);

                    break;

                case 2:
                    if (curr.Item1 > 0)
                        connectsBackwards = grid[curr.Item1 - 1][curr.Item2] == 3 || grid[curr.Item1 - 1][curr.Item2] == 4 || grid[curr.Item1 - 1][curr.Item2] == 2;
                    if (curr.Item1 < grid.Length - 1)
                        connectsForwards = grid[curr.Item1 + 1][curr.Item2] == 2 || grid[curr.Item1 + 1][curr.Item2] == 5 || grid[curr.Item1 + 1][curr.Item2] == 6;

                    if ((curr.Item1 - 1, curr.Item2) != prev && connectsBackwards && !visited.Contains((curr.Item1 - 1, curr.Item2)))
                        isValid = Malzahar((curr.Item1 - 1, curr.Item2), curr, grid, visited);
                    if (isValid)
                        break;
                    if ((curr.Item1 + 1, curr.Item2) != prev && connectsForwards && !visited.Contains((curr.Item1 + 1, curr.Item2)))
                        isValid = Malzahar((curr.Item1 + 1, curr.Item2), curr, grid, visited);
                    break;

                case 3:
                    if (curr.Item2 > 0)
                        connectsBackwards = grid[curr.Item1][curr.Item2 - 1] == 4 || grid[curr.Item1][curr.Item2 - 1] == 6 || grid[curr.Item1][curr.Item2 - 1] == 1;
                    if (curr.Item1 < grid.Length - 1)
                        connectsForwards = grid[curr.Item1 + 1][curr.Item2] == 2 || grid[curr.Item1 + 1][curr.Item2] == 5 || grid[curr.Item1 + 1][curr.Item2] == 6;

                    if ((curr.Item1, curr.Item2 - 1) != prev && connectsBackwards && !visited.Contains((curr.Item1, curr.Item2 - 1)))
                        isValid = Malzahar((curr.Item1, curr.Item2 - 1), curr, grid, visited);
                    if (isValid)
                        break;
                    if ((curr.Item1 + 1, curr.Item2) != prev && connectsForwards && !visited.Contains((curr.Item1 + 1, curr.Item2)))
                        isValid = Malzahar((curr.Item1 + 1, curr.Item2), curr, grid, visited);
                    break;

                case 4:
                    if (curr.Item2 < grid[0].Length - 1)
                        connectsBackwards = grid[curr.Item1][curr.Item2 + 1] == 1 || grid[curr.Item1][curr.Item2 + 1] == 3 || grid[curr.Item1][curr.Item2 + 1] == 5;
                    if (curr.Item1 < grid.Length - 1)
                        connectsForwards = grid[curr.Item1 + 1][curr.Item2] == 2 || grid[curr.Item1 + 1][curr.Item2] == 5 || grid[curr.Item1 + 1][curr.Item2] == 6;

                    if ((curr.Item1, curr.Item2 + 1) != prev && connectsBackwards && !visited.Contains((curr.Item1, curr.Item2 + 1)))
                        isValid = Malzahar((curr.Item1, curr.Item2 + 1), curr, grid, visited);
                    if (isValid)
                        break;
                    if ((curr.Item1 + 1, curr.Item2) != prev && connectsForwards && !visited.Contains((curr.Item1 + 1, curr.Item2)))
                        isValid = Malzahar((curr.Item1 + 1, curr.Item2), curr, grid, visited);
                    break;

                case 5:
                    if (curr.Item2 > 0)
                        connectsBackwards = grid[curr.Item1][curr.Item2 - 1] == 4 || grid[curr.Item1][curr.Item2 - 1] == 6 || grid[curr.Item1][curr.Item2 - 1] == 1;
                    if (curr.Item1 > 0)
                        connectsForwards = grid[curr.Item1 - 1][curr.Item2] == 3 || grid[curr.Item1 - 1][curr.Item2] == 4 || grid[curr.Item1 - 1][curr.Item2] == 2;

                    if ((curr.Item1, curr.Item2 - 1) != prev && connectsBackwards && !visited.Contains((curr.Item1, curr.Item2 - 1)))
                        isValid = Malzahar((curr.Item1, curr.Item2 - 1), curr, grid, visited);
                    if (isValid)
                        break;
                    if ((curr.Item1 - 1, curr.Item2) != prev && connectsForwards && !visited.Contains((curr.Item1 - 1, curr.Item2)))
                        isValid = Malzahar((curr.Item1 - 1, curr.Item2), curr, grid, visited);
                    break;

                case 6:
                    if (curr.Item2 < grid[0].Length - 1)
                        connectsBackwards = grid[curr.Item1][curr.Item2 + 1] == 1 || grid[curr.Item1][curr.Item2 + 1] == 3 || grid[curr.Item1][curr.Item2 + 1] == 5;
                    if (curr.Item1 > 0)
                        connectsForwards = grid[curr.Item1 - 1][curr.Item2] == 3 || grid[curr.Item1 - 1][curr.Item2] == 4 || grid[curr.Item1 - 1][curr.Item2] == 2;

                    if ((curr.Item1, curr.Item2 + 1) != prev && connectsBackwards && !visited.Contains((curr.Item1, curr.Item2 + 1)))
                        isValid = Malzahar((curr.Item1, curr.Item2 + 1), curr, grid, visited);
                    if (isValid)
                        break;
                    if ((curr.Item1 - 1, curr.Item2) != prev && connectsForwards && !visited.Contains((curr.Item1 - 1, curr.Item2)))
                        isValid = Malzahar((curr.Item1 - 1, curr.Item2), curr, grid, visited);
                    break;
            }

            return isValid;
        }
    }
}
