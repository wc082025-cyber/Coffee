namespace Coffee
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();

            Console.WriteLine("Welcome to elitist coffe, may I take your order?");
            Console.WriteLine("Choose type of coffee carefully, we will judge you depending on choice");
            Console.Write("(espresso, latte, macchiato, cappuccino, cortado, mocca, americano, kopi luwak, filter):");
            string type = Console.ReadLine();

            Console.WriteLine("Do you want something else? (cow milk, soy milk, oat milk, almond milk, breast milk, no milk, piss ):");
            string milk = Console.ReadLine();

            Coffee order = new Coffee(type, milk);
            order.ShowOrder();
        }
    }
}
