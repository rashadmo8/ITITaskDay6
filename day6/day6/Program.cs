using System.Collections;

namespace day6
{
    public class FixedSizeList<T>
    {
        private T[] items;
        private int count;

        public FixedSizeList(int capacity)
        {
            if (capacity <= 0)
                Console.WriteLine("capacity must be >0");

            items = new T[capacity];
            count = 0;
        }

        public void Add(T item)
        {
            if (count >= items.Length)
                Console.WriteLine("List is full. Cannot add more elements.");
            items[count++] = item;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count) 
            {
                Console.WriteLine("Invalid index.");
                
            }
               
            return items[index];
        }
    }
    public class Range<T> where T : IComparable<T>
    {
        private T Min { get; set; }
        private T Max { get; set; }

        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
                Console.WriteLine("min can not be greater than max");
            Min = min;
            Max = max;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }

        public dynamic Length()
        {
            return (dynamic)Max - (dynamic)Min;
        }
    }

    internal class Program
    {
        public static int FindFirstUnique(string s)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();

            foreach (char c in s)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }

        
            for (int i = 0; i < s.Length; i++)
            {
                if (freq[s[i]] == 1)
                    return i;
            }
            return -1;
        }
        public static void Sort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
        }
        public static void Reverse(ArrayList list)
        {
            int left = 0, right = list.Count - 1;

            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;

                left++;
                right--;
            }
        }
        public static List<int> GetEvenNumbers(List<int> numbers)
        {
            List<int> evens = new List<int>();
            foreach (var num in numbers)
            {
                if (num % 2 == 0)
                    evens.Add(num);
            }
            return evens;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }



}
