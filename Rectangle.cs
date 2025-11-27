using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day02_Solution
{
    internal struct Rectangle
    {
        #region Attributes
        private double height;
        private double width; 
        #endregion

        #region Properities

        public double Height
        {
            get { return height; }
            set {

                if (value <= 0)
                    Console.WriteLine("height can't zero or negative value");
                else 
                    height = value;
            
            }
        }


        public double Width
        {
            get { return width; }
            set
            {

                if (value <= 0)
                    Console.WriteLine("width can't zero or negative value");
                else
                    width = value;

            }
        }

        public double Area
        {
            get => height * width;
        }




        #endregion

        #region Constructors
        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        } 
        #endregion

        public void DisplayInfo()
        {
            Console.WriteLine($"Height is: {height} ");
            Console.WriteLine($"Width is: {width} ");
            Console.WriteLine($"Area is: {Area} ");
        }
    }
}
