using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPtask4
{
    internal class Rectangle
    {
         int Width { get; set; }
         int Height {  get; set; }

        public Rectangle()
        {
            Width = 0;
            Height = 0;
        }
        public Rectangle(int width, int height)
        {
              Width = width;
            Height = height;
        }

        public Rectangle(int value)
        {
            Width = value;
            Height = value;
        }
    }
}
