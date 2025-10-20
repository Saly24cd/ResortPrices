using static System.Console; 
namespace ResortPrices
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] prices = {200, 180, 160, 145};
            int nights;
            double nightlyPrice = 0;


            Write("How many nights are you staying? ");
            nights = Convert.ToInt32(ReadLine());

            if (nights == 1 || nights == 2)
                nightlyPrice = prices[0];
            if (nights == 3 || nights == 4)
                nightlyPrice = prices[1];
            if (nights == 5 || nights == 6 || nights == 7)
                nightlyPrice = prices[2];
            if (nights >= 8)
                nightlyPrice = prices[3];

            WriteLine("Price per night is {0:C}", nightlyPrice);
            WriteLine("Total for {0} night(s) is {1:C}", nights, (nights * nightlyPrice));
        }
    }
}
