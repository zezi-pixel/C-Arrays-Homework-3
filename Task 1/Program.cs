namespace Arrays_Homework_3;

class Program
{
    static void Main()
    {
        string[] input = Console.ReadLine().Split(' ');
        int[] numbers = new int[input.Length];
        int changed = 0;

        for (int i = 0; i < input.Length; i++)
        {
            numbers[i] = int.Parse(input[i]);
            if (numbers[i] % 2 != 0)
            {
                numbers[i]++;
                changed++;
            }
        }
        Console.WriteLine(string.Join(" ", numbers));
        Console.WriteLine("Changed: " + changed);
    }
}
