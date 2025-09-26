namespace Coffee
{
    public class Coffee
    {
        public string Type { get; set; }
        public string Milk { get; set; }

        public Coffee(string type)
        {
            Type = type;
            Milk = "";
        }

        public Coffee(string type, string milk)
        {
            Type = type;
            Milk = milk;
        }

        public void ShowOrder()
        {
            Console.WriteLine($"You have ordered:{Type} with {Milk}.");
            
            string milkLower = Milk.ToLower();
            string typeLower = Type.ToLower();

            if (typeLower == "espresso" && (string.IsNullOrWhiteSpace(Milk) || milkLower == "no milk"))
            {
                Console.WriteLine("One Espresso coming right up.");
            }
            else if (milkLower == "breast milk")
            {
                Console.WriteLine("I knew you was a pervert. Get the fuck out before I call the police!");
            }
            else
            {
                Console.WriteLine("Why dont you just go and piss in a cup and mix it with cat piss");
            }
        }
    }
}