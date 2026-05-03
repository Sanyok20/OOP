namespace Array_dz
{

    class Freezer
    {
        private string model;
        private string producer;
        private int min_temp;
        private int max_temp;
        private int volume;
        private int powerUsage;

        public Freezer() : this("no model", "no producer", -10, 0, 100, 200) { }
        public Freezer(string model, string producer) : this(model, producer, -18, -5, 150, 300) { }

        public Freezer(string model, string producer, int min_temp, int max_temp, int volume, int powerUsage)
        {
            this.model = model;
            this.producer = producer;
            this.min_temp = min_temp;
            this.max_temp = max_temp;
            this.volume = volume;
            this.powerUsage = powerUsage;
        }

        public override string ToString()
        {
            Console.WriteLine();
            return $"Model: {model}, Producer: {producer}, Min temp: {min_temp}, Max Temp: {max_temp}, Volume: {volume}, PowerUsage: {powerUsage}";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Freezer[] freezers = new Freezer[5];

            freezers[0] = new Freezer();
            freezers[1] = new Freezer("F25B36G89", "Samsung");
            freezers[2] = new Freezer("L36N27K65", "LG", -20, -10, 200, 400);
            freezers[3] = new Freezer("X38R25T97", "Bosch", -25, -15, 250, 450);
            freezers[4] = new Freezer("S44G64P89", "Whirlpool", -22, -12, 300, 500);

            foreach (var f in freezers)
            {
                Console.WriteLine(f);
            }
        }
    }
}
