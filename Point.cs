using System;
using System.Collections.Generic;
using System.Text;

namespace operator_overloading_c_
{
    public class Point
    {
        int x, y;


        public int X { get { return x; } set { x = value; } }
        public int Y { get { return y; } set { y = value; } }


        public override string ToString()
        {
            return $"x = {x} , y = {y}";
        }

        #region chain constructor
        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public Point(int x):this(x, 0)
        {

        }
        public Point() : this(0, 0)
        {

        }
        #endregion

        #region plus and minus 
        public static Point operator+ (Point p1, Point p2)
        {
            return new Point(p1.x + p2.x, p1.y + p2.y);
        }
        public static Point operator +(Point p1, int n)
        {
            return new Point(p1.x + n, p1.y + n);
        }

        public static Point operator- (Point p1, Point p2)
        {
            return new Point(p1.x - p2.x, p1.y - p2.y);
        }
        public static Point operator -(Point p1, int n)
        {
            return new Point(p1.x - n, p1.y - n);
        }
        #endregion

        #region compare 
        public static bool operator > (Point p1, Point p2)
        {
            return (p1.x > p2.x && p1.y > p2.y );
        }

        public static bool operator <(Point p1, Point p2)
        {
            return (p1.x < p2.x && p1.y < p2.y);
        }
        public static bool operator ==(Point p1 , Point p2)
        {
            return (p1.x == p2.x && p1.y == p2.y);
        }
        public static bool operator !=(Point p1, Point p2)
        {
            return (p1.x != p2.x || p1.y != p2.y);
        }
        #endregion

        #region ++ and --
        public static Point operator++(Point p1 )
        {
            return new Point(++p1.x, ++p1.y);
        }
        public static Point operator--(Point p1 )
        {
            return new Point(--p1.x, --p1.y);
        }
        #endregion

        #region multiplication and division

        public static Point operator *(Point p1, Point p2)
        {
            return new Point(p1.x * p2.x, p1.y * p2.y);
        }
        public static Point operator * (Point p , int m)
        {
            return new Point(p.x * m, p.y * m);
        }
        public static Point operator /(Point p1, Point p2)
        {
            if(p2.x == 0 || p2.y == 0)
            {
                Console.WriteLine("error you can not divide by zero");
                return new Point(p1.X, p1.Y);
            }
            return new Point(p1.x / p2.x, p1.y / p2.y);
        }
        public static Point operator / (Point p, int m)
        {
            if (m == 0)
            {
                Console.WriteLine("error you can not divide by zero");
                return new Point(p.X, p.Y);
            }
            else
            {
                return new Point(p.x / m, p.y / m);
            }
        }
        #endregion

        #region MOD

        public static Point operator % (Point p , int m)
        {
            if (m == 0)
            {
                Console.WriteLine("error you can not take the mod of zero");
                return new Point(p.X, p.Y);
            }
            else
            {
                return new Point(p.x % m, p.y % m);
            }
        }

        public static Point operator %(Point p1 ,Point p2)
        {
            if (p2.x == 0 || p2.y == 0)
            {
                Console.WriteLine("error you can not take the mod of zero");
                return new Point(p1.X, p1.Y);
            }
            else
            {
                return new Point(p1.x % p2.x, p1.y % p2.y);
            }
        }
        #endregion

    }
}
