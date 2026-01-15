using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 排序演算法
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 66, 30, 69, 67, 62, 47, 68, 32, 64, 79 };
            int start = 0;
            int end = numbers.Length - 1;
            QuickSort(numbers, start, end);
        }
        static void QuickSort(int[] numbers, int start, int end)
        {
            int pivot = numbers[start];
            int left = start;
            int right = end;
            while (left != right)
            {
                while (numbers[right] > pivot)
                    right--;
                (numbers[right], numbers[left]) = (numbers[left], numbers[right]);

                while (numbers[left] < pivot)
                    left++;
                (numbers[right], numbers[left]) = (numbers[left], numbers[right]);
            }
            if (left > start)
            {
                QuickSort(numbers, start, left - 1);
            }
            if (right < end)
            {
                QuickSort(numbers, right + 1, end);
            }

        }

    }
}
