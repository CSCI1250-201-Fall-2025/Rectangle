using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rectangle
{
    internal class Rectangle
    {
        //private int length;
        public int Length { get; set; }
        //private int width;
        public int Width { get; set; }

        public Rectangle()
        {
            Length = 0;
            this.Width = 0;
        }
        public Rectangle(int l, int w)
        {
            Length = l;
            this.Width = w;
        }

        public int Area()
        {
            return Length * Width;
        }

        public int Parameter()
        {
            return (2 * Length) + (2 * Width);
        }

        //public int GetLength()
        //{
        //    return length;
        //}

        //public int GetWidth()
        //{
        //    return width;
        //}

        //public void SetLength(int l)
        //{
        //    length = l;
        //}

        //public void SetWidth(int w)
        //{
        //    width = w;
        //}
    }
}
