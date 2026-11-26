namespace Task_5;

class Program
{
    static void Main(string[] args)
    {
        int[,] matrix =
        {
            { 1, 2, 3, 4 },
            { 5, 6, 7, 8 },
            { 9, 10, 11, 12 }
        };
        Console.WriteLine($"Rows: {matrix.GetLength(0)}");
        Console.WriteLine($"Columns: {matrix.GetLength(1)}");
        Console.WriteLine($"Cells: {matrix.Length}");
        Console.WriteLine("The grid:");

        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            for (int column = 0; column < matrix.GetLength(1); column++)
            {
                Console.Write(matrix[row, column] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine($"Row 1, column 2: {matrix[1, 2]}");
    }
}