using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rectangle
{
    internal class CafeItem
    {
        private string name;
        private decimal price;
        private int quant;

        public CafeItem(string name, decimal price, int quant)
        {
            this.name = name;
            this.price = price;
            this.quant = quant;
        }

        public string DisplayItem()
        {
            return $"Item: {name} | Price: {price.ToString("C")} | Quantity: {quant}";
        }

        public decimal TotalCost()
        {
            return price * quant;
        }
    }
}
