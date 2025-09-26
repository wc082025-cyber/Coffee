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

            if (Type.ToLower() == "espresso" && string.IsNullOrWhiteSpace(Milk))
            {
                Console.WriteLine("One Espresso coming right up.");
            }
            else if (Milk.ToLower() == "breast milk")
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