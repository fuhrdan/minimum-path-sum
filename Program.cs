//*****************************************************************************
//** 64. Minimum Path Sum                                           leetcode **
//*****************************************************************************
//** Across the grid each number weighs the way,                             **
//** Choosing the lighter cost at every stay.                                **
//** From top and left the sums align,                                       **
//** Till the smallest path is found in time.                                **
//*****************************************************************************

int minPathSum(int** grid, int gridSize, int* gridColSize)
{
    int m = gridSize;
    int n = gridColSize[0];
    int retval = 0;

    if (m == 0 || n == 0)
    {
        return 0;
    }

    int** dp = (int**)malloc(sizeof(int*) * m);
    for (int i = 0; i < m; i++)
    {
        dp[i] = (int*)malloc(sizeof(int) * n);
    }

    dp[0][0] = grid[0][0];

    for (int i = 1; i < m; i++)
    {
        dp[i][0] = dp[i - 1][0] + grid[i][0];
    }

    for (int j = 1; j < n; j++)
    {
        dp[0][j] = dp[0][j - 1] + grid[0][j];
    }

   for (int i = 1; i < m; i++)
    {
        for (int j = 1; j < n; j++)
        {
            int up = dp[i - 1][j];
            int left = dp[i][j - 1];
            dp[i][j] = grid[i][j] + (up < left ? up : left);
        }
    }

    retval = dp[m - 1][n - 1];

    for (int i = 0; i < m; i++)
    {
        free(dp[i]);
    }
    free(dp);

    return retval;
}