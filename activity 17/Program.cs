internal class Program
{
    private static void Main(string[] args)
    {
        HashSet<string> words = new HashSet<string>();

        for (int i = 0; i < 5; i++)
        {
            Console.Write("Enter sentence: ");
            string sentence = Console.ReadLine().ToLower();
            foreach (var word in sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                words.Add(word);
            }
        }
    }
}