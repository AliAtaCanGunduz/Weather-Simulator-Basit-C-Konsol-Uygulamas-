namespace WeatherSimulator
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of days to simulate: ");
            
            int days = int.Parse(Console.ReadLine());
            int[] temperatures = new int[days];
            string[] conditions = { "Sunny", "Cloudy", "Rainy", "Stormy", "Snowy" };
            string[] weatherConditions = new string[days];
            Random rand = new Random();
            for (int i = 0; i < days; i++)
            {
                temperatures[i] = rand.Next(-10, 35);
                weatherConditions[i] = conditions[rand.Next(conditions.Length)];

                
            }
            double averageTemp = CalculateAverage(temperatures);
            Console.WriteLine($"Average Temperature over {days} days: {averageTemp}°C");
            Console.WriteLine($"The max temp was: {temperatures.Max()}");
            Console.WriteLine($"The min temp was: {temperatures.Min()}");
            string mostCommon = MostCommonCondition(weatherConditions);

            Console.WriteLine($"The most common weather condition was: {mostCommon}");

        }
        static double CalculateAverage(int[] temps)
        {
            double sum = 0;
            foreach (int item in temps)
            {
                sum += item;
            }
            double average = sum / temps.Length;
            return average;

        }
        static string MostCommonCondition(string[] conditions)
        {
            int maxCount = 0;
            string mostCommon = conditions[0];
            for(int i = 0; i < conditions.Length; i++)
            {
                int count = 0;
                for(int j = 0; j < conditions.Length; j++)
                {
                    if (conditions[i] == conditions[j])
                    {
                        count++;
                    }
                }
                if (count > maxCount)
                {
                    maxCount = count;
                    mostCommon = conditions[i];
                }
            }
            return mostCommon;

        }
    }
}
