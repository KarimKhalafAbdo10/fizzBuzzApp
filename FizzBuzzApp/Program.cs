namespace FizzBuzzApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
                var detector = new FizzBuzzDetector();
                var result = detector.GetOverlappings("Mary had a little lamb\nLittle lamb, little lamb\nMary had a little lamb\nIt's fleece was white as snow");
                Console.WriteLine(result.Output);
                Console.WriteLine("count: " + result.TotalCount);
            
        }
    }
}
