using System;
using operator_overloading_c_;

namespace operator_overloading_c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Point p1 = new Point(10,20);
            Point p2 = new Point(3,6);
            Point p3 = new Point();


            Console.WriteLine($"apply operator p1 + p2   :    {p1 + p2}");
            Console.WriteLine($"apply operator p1 - p2   :    {p1 - p2}");
            Console.WriteLine($"apply operator p1 - 3    :    {p1 - 3}");
            Console.WriteLine($"apply operator p1 + 2    :    {p1 + 2}");
            Console.WriteLine($"apply operator p2++      :    {p2++}");
            Console.WriteLine($"apply operator p2--      :    {p2--}");
            Console.WriteLine($"apply operator p1 == p2  :    {p1 == p2}");
            Console.WriteLine($"apply operator p1 != p2  :    {p1 != p2}");
            Console.WriteLine($"apply operator p1 > p2   :    {p1 > p2}");
            Console.WriteLine($"apply operator p1 < p2   :    {p1 < p2}");
            Console.WriteLine($"apply operator p1 * 3    :    {p1 * 3}");
            Console.WriteLine($"apply operator p1 * p2   :    {p1 * p2}");
            Console.WriteLine($"apply operator p1 / p2   :    {p1 / p2}");
            Console.WriteLine($"apply operator p1 / 5    :    {p1 / 5}");
            Console.WriteLine($"apply operator p1 % p2   :    {p1 % p2}");
            Console.WriteLine($"apply operator p2 % 5    :    {p2 % 5}");

            Console.WriteLine($"apply operator p1 / p3    :    {p1 / p3}");
        }
    }
}
