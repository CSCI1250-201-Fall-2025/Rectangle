using System.Net.Http.Headers;

namespace Rectangle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var rect1 = new Rectangle(10, 10);
            //var rect2 = new Rectangle(25, 8);

            //rect1.Length = 9;


            //var rect3 = new Rectangle();

            //rect3.Length = int.Parse(Console.ReadLine());
            //rect3.Width = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("What is the length of the rectangle.");
            //int l = int.Parse(Console.ReadLine());
            //Console.WriteLine("What is the width of the rectangle.");
            //int w = int.Parse(Console.ReadLine());


            //var rect4 = new Rectangle(l, w);
           
            
            
            List<CafeItem> items = new List<CafeItem>();
            bool keepGoing = true;
            while (keepGoing)
            {
                Console.Write("What is the name of item you want to add? ");
                string name = Console.ReadLine();
                Console.Write("What is the price of this item? ");
                decimal price = Convert.ToDecimal(Console.ReadLine());
                Console.Write("How many of this item do you want? ");
                int quant = Convert.ToInt32(Console.ReadLine());
                items.Add(new CafeItem(name, price, quant));

                Console.WriteLine("Do you want to keep going? (Y/N)");
                if (Console.ReadLine().ToUpper()[0] == 'N')
                {
                    keepGoing = false;
                }
            }
            decimal totalCost = 0;

            foreach (CafeItem item in items)
            {
                totalCost += item.TotalCost();
                Console.WriteLine(item.DisplayItem());
            }

            Console.WriteLine($"The total cost is: {totalCost.ToString("C")}");

           

            


        }
    }
}
