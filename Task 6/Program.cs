namespace Task_6;

class Program
{
    static void Main(string[] args)
    {
        int[,] matrix =
        {
            { 4, -2, 7 },
            { -5, 3, -1 },
            { 6, 0, -8 }
        };
        Console.WriteLine("At the start:");

        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            for (int column = 0; column < matrix.GetLength(1); column++)
            {
                Console.Write(matrix[row, column] + " ");
            }
            Console.WriteLine();
        }
        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            for (int column = 0; column < matrix.GetLength(1); column++)
            {
                if (matrix[row, column] < 0)
                {
                    matrix[row, column] = 0;
                }
            }
        }
        Console.WriteLine("After the changes:");
        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            for (int column = 0; column < matrix.GetLength(1); column++)
            {
                Console.Write(matrix[row, column] + " ");
            }
            Console.WriteLine();
        }
    }
}