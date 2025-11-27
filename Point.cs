using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day02_Solution
{
    internal struct Point
    {
        #region Properties
        public double X { get; set; }
        public double Y { get; set; }
        #endregion

        #region Constructors
        public Point(double x, double y)
        {
            X = x;
            Y = y;
        } 


        #endregion

        public double CalculateDistanceBetween(Point Other)
        {
            double X_diff = Math.Pow(X - Other.X, 2);
            double Y_diff = Math.Pow(Y - Other.Y, 2);
            return Math.Sqrt(X_diff + Y_diff);
        }
    }
}
