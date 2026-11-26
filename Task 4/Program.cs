namespace Task_4;

class Program
{
    static void Main(string[] args)
    {
        string[] input = Console.ReadLine().Split(' ');
        int[] numbers = new int[input.Length];
        
        for (int i = 0; i < input.Length; i++)
        {
            numbers[i] = int.Parse(input[i]);
        }
        for (int i = 1; i < numbers.Length; i++)
        {
            numbers[i] = numbers[i - 1] + numbers[i];
        }
        Console.WriteLine(string.Join(" ", numbers));
    }
}