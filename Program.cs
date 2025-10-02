// See https://aka.ms/new-console-template for more information

/*You are given an n x n 2D matrix representing an image, rotate the image by 90 degrees (clockwise).

You have to rotate the image in-place, which means you have to modify the input 2D matrix directly. DO NOT allocate another 2D matrix and do the rotation.*/



class RotateImage
{
    static void Rotate(int[,] matrix)
    {
        int n = matrix.GetLength(0);

        // transpose the matrix
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                int tmp = matrix[i, j];
                matrix[i, j] = matrix[j, i];
                matrix[j, i] = tmp;
            }
        }

        // vertical mirror (reverse each row in the matrix)
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n / 2; j++)
            {
                int tmp = matrix[i, j];
                matrix[i, j] = matrix[i, n - 1 - j];
                matrix[i, n - 1 - j] = tmp;
            }
        }
    }

    static void PrintMatrix(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        Console.Write("[");
        for (int i = 0; i < rows; i++)
        {
            Console.Write("[");
            for (int j = 0; j < cols; j++)
            {
                Console.Write(matrix[i, j]);
                if (j < cols - 1) Console.Write(",");
            }
            Console.Write("]");
            if (i < rows - 1) Console.Write(",");
        }
        Console.WriteLine("]");
    }

    static void Main()
    {
        int[,] m1 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
        Rotate(m1);
        PrintMatrix(m1);

        int[,] m2 =
        {
            { 5, 1, 9, 11 },
            { 2, 4, 8, 10 },
            { 13, 3, 6, 7 },
            { 15, 14, 12, 16 }
        };
        Rotate(m2);
        PrintMatrix(m2);
    }
}




