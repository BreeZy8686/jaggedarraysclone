using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jagged_Arrays_1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[][] jaggedArray = new int[3][];
            jaggedArray[0] = new int[4] { 44, 60, 57, 64 };
            jaggedArray[1] = new int[3] { 39, 47, 71 };
            jaggedArray[2] = new int[5] { 62, 76, 82, 90, 70 };

            // Display the jagged array
            Console.WriteLine("Jagged Array:");
            for(int i = 0; i < jaggedArray.Length; i++)
            {
                int sum = 0;
                for (int j = 0; j < jaggedArray[i].Length; j++)
                {
                    sum += jaggedArray[i][j];
                }
                double average = (double)sum / jaggedArray[i].Length;
                Console.WriteLine($"Array {i + 1}: Average = {average:F2}");
            }
        }

        }
    }
