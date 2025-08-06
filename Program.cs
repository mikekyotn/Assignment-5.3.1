namespace Assignment_5._3._1
{
    //Given an integer array of 0s and 1s representing empty/fill flower plots
    //Determine if you can plot n new flowers without violating no-adjacent rule.
    //No adjacent rule means plots on either side of flower must be empty - 0s.
    //Status: Complete
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] flowerBed = { 1, 0, 0, 0, 0, 0, 0, 1 };
            foreach (int i in flowerBed)
            {
                Console.Write(i + "");
            }
            Console.WriteLine();
            PrintOutput(flowerBed, 1); //T
            PrintOutput(flowerBed, 2); //T
            PrintOutput(flowerBed, 3); //F
            Console.ReadKey();

        }
        //iterate through array
        //-count set of 3 zeros
        //- when get 1 set decrement n and reset zerosCounter to 1
        //- if n = 0 return true to exit
        //if n >0 at the end return false
        static bool CanPlotFlowers(int[] flowerPlots, int flowers)
        {
            int zeroCounter = 0;
            for (int i = 0; i < flowerPlots.Length; i++)
            {
                if (flowerPlots[i] == 0)
                    zeroCounter++; 
                else
                    zeroCounter = 0;

                if (zeroCounter == 3)
                {
                    zeroCounter = 1; //reset, accounts for last 0 in previous set
                    flowers--;
                }

                if (flowers == 0)
                    return true;                
            }
            return false;
        }
        static void PrintOutput(int[] flowerPlots, int n)
        {
            Console.WriteLine($"Plant {n} flower(s): {CanPlotFlowers(flowerPlots, n)}");
        }
    }
}
