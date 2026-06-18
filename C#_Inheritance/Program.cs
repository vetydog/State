namespace C__Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Republic r = new Republic(
                "President Smith",
                "France",
                "Election",
                67000000,
                "5 years",
                "Semi-presidential"
            );

            Kingdom k = new Kingdom(
                "King Felipe VI",
                "Spain",
                "Hereditary",
                47000000,
                "Life"
            );

            Monarchy m = new Monarchy(
                "King Charles III",
                "United Kingdom",
                "Hereditary",
                67000000,
                "Life",
                "Windsor"
            );

            Console.WriteLine("REPUBLIC");
            r.Show();
            r.ChangeLeader("Macron", "5 years");
            Console.WriteLine();

            Console.WriteLine("KINGDOM");
            k.Show();
            k.ChangeLeader("New King", "ignored");
            Console.WriteLine();

            Console.WriteLine("MONARCHY");
            m.Show();
            m.ChangeLeader("Someone else", "ignored");
            Console.WriteLine();

            
            Console.WriteLine("COMPARISON");
            Console.WriteLine($"Republic bigger than Kingdom {r.IsBiggerThan(k)}");

            Console.ReadLine();
        }
    }
}
