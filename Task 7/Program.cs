namespace Task_7;

class Program
{
    static void Main(string[] args)
    {
        string[] dimensions = Console.ReadLine().Split(' ');
        int rows = int.Parse(dimensions[0]);
        int columns = int.Parse(dimensions[1]);
        int[,] matrix = new int[rows, columns];
        int sum = 0;
        
        for (int row = 0; row < rows; row++)
        {
            string[] input = Console.ReadLine().Split(' ');

            for (int column = 0; column < columns; column++)
            {
                matrix[row, column] = int.Parse(input[column]);
                sum += matrix[row, column];
            }
        }
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                Console.Write(matrix[row, column] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine($"Sum: {sum}");
    }
}