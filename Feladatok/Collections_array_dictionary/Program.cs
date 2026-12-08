namespace Collections_array_dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
         
            int[] dailyVisitors = { 120, 180, 150, 240, 300 };
          
            for (int i = 0; i < dailyVisitors.Length; i++)
            {
                Console.WriteLine($"{i + 1}. nap: {dailyVisitors[i]} látogató");
            }
          
            int sum = 0;
            for (int i = 0; i < dailyVisitors.Length; i++)
            {
                sum += dailyVisitors[i];
            }
            double average = (double)sum / dailyVisitors.Length;
            Console.WriteLine($"Összes látogató: {sum}");
            Console.WriteLine($"Napi átlag: {average}");
          
            Dinosaur[] dinosaurs = new Dinosaur[6];
            dinosaurs[0] = new Dinosaur("Rex", 12, 8000, true);
            dinosaurs[1] = new Dinosaur("Blue", 5, 150, true);
            dinosaurs[2] = new Dinosaur("Leafy", 20, 6000, false);
            dinosaurs[3] = new Dinosaur("Spike", 15, 4000, false);
            dinosaurs[4] = new Dinosaur("Tiny", 2, 3, true);
            dinosaurs[5] = new Dinosaur("Thunder", 30, 25000, false);
            
            Console.WriteLine($"Elemszám: {dinosaurs.Length}");
            Console.WriteLine($"Első: {dinosaurs[0].Name}");
            Console.WriteLine($"Utolsó: {dinosaurs[dinosaurs.Length - 1].Name}");
        
            int carnivoreCount = 0;
            for (int i = 0; i < dinosaurs.Length; i++)
            {
                if (dinosaurs[i].IsCarnivore)
                {
                    carnivoreCount++;
                }
            }
            Console.WriteLine($"Húsevők száma: {carnivoreCount}");

            for (int i = 0; i < dinosaurs.Length; i++)
            {
                if (dinosaurs[i].Weight > 1000)
                {
                    Console.WriteLine(dinosaurs[i].Name);
                }
            }

            Dinosaur heaviest = dinosaurs[0];
            for (int i = 1; i < dinosaurs.Length; i++)
            {
                if (dinosaurs[i].Weight > heaviest.Weight)
                {
                    heaviest = dinosaurs[i];
                }
            }
            Console.WriteLine($"Legnehezebb: {heaviest.Name}, {heaviest.Weight} kg");

            Dictionary<int, int> visitorCount = new Dictionary<int, int>()
            {
                [101] = 350,
                [102] = 420,
                [103] = 280,
                [104] = 510,
                [105] = 650,

            };
        }
    }
}
