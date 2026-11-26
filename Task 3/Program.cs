namespace Task_3;

class Program
{
    static void Main(string[] args)
    { 
        string[] input = Console.ReadLine().Split(' ');
        int find = int.Parse(Console.ReadLine());
        int replace = int.Parse(Console.ReadLine());
        int[] numbers = new int[input.Length];

        for (int i = 0; i < input.Length; i++)
        {
            numbers[i] = int.Parse(input[i]);
            
            if (numbers[i] == find)
            {
                numbers[i] = replace;
            }
        }
        Console.WriteLine(string.Join(" ", numbers));
    }
}