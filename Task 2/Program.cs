    namespace Task_2;

    class Program
    {
        static void Main(string[] args)
        {
            string[] input = Console.ReadLine().Split(' ');
            int replaced = 0;
            int[] numbers = new int[input.Length];
            
            for (int i = 0; i < input.Length; i++)
            {
                numbers[i] = int.Parse(input[i]);
                if (numbers[i] < 0)
                {
                    numbers[i] = 0;
                    replaced++;
                }
            }
            Console.WriteLine(string.Join(" ", numbers));
            Console.WriteLine("Replaced: " + replaced);
        }
    }