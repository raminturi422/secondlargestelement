using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace secondlargestelement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the size of the array:");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            Console.WriteLine("Enter the element:");
            for(int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }
            int first = int.MinValue;
            int second = int.MinValue;
            foreach (int num in arr)
            {
                if (num > first)
                {
                    second = first;
                    first = num;
                }
                else if (num > second)
                {
                    if(num != first)
                    {
                        second = num;
                    }
                   
                }
            }
            if (second == int.MinValue)
            {
                Console.WriteLine("There is no second largest element.");
            }
            else
            {
                Console.WriteLine("The second largest element is: " + second);
            }
        }
    }
}
