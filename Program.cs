using System.ComponentModel;

namespace Assignment_4
{
    internal class Program
    {
        // passing value type by reference
        public static void swapRef(ref int x, ref int y)
        {
            int temp = x;
            x = y;
            y = temp;
        }

        public static void swap(int x, int y)
        {
            int temp = x;
            x = y;
            y = temp;
        }

        public static void changeIndex0(int[] arr)
        {
            arr[0] = 100;
        }
        //passing reference type by reference
        public static void changeIndex0ByRef(ref int[] arr)
        {
            arr[0] = 200;
        }

        //problem 3 function
        public static void SumSub(int x, int y, out int sum, out int sub)
        {
            sum = x + y;
            sub = x - y;
        }

        // problem 4 function
        public static int SumOfIntDigits(int x)
        {
            char[] digits = x.ToString().ToCharArray();
            int sum = 0;
            for(int i = 0; i < digits.Length; i++)
            {
                sum += int.Parse(digits[i].ToString());
            }
            return sum;
        }

        public static bool IsPrime(int num)
        {
            for(int i = 2; i<= Math.Sqrt(num); i++)
            {
                if (num % i == 0)
                    return false;
            }
            return true;
        }

        // problem 6 function
        public static void MinMax(int[] arr, out int min, out int max)
        {
            min = arr.Min();
            max = arr.Max();
        }

        // problem 7 function
        public static double Factorial(int n)
        {
            int fact = 1;
            int sum = 0;
            for(int i = n; i >=1; i--)
            {
                //5     5*4
                fact = (fact* n);
                sum = fact; //5
                n--;
            }
            return sum;
        }

        // problem 8 function
        public static string ChangeChar(string word, int index, char letter)
        {
            if (index < 0 || index >= word.Length)
            {
                return "Invalid index";
            }
            else
            {
                string newword = word.Replace(word[index], letter);
                return newword;
            }
        }
        static void Main(string[] args)
        {
            #region Problem1
            /*
                Passing parameters by value is like creating a copy of the parameters within the function scope.
            and it will be destroyed after the function execution is completed, so We cannot notice the effection outside the function.
            Passing parameters by reference means passing the address of the parameter to the function, so what ever changes we make to the parameter inside the function will be reflected outside the function as well.
                */
            //int x = 5, y = 10;
            //Console.WriteLine($"Before Swap: x = {x}, y = {y}");
            //swapRef(ref x, ref y);
            //Console.WriteLine($"After Swap (by reference): x = {x}, y = {y}");
            //Console.WriteLine("=================================================================================");
            //int o = 2, z = 3;
            //Console.WriteLine($"Before Swap: o = {o}, z = {z}");
            //swap( x,  y);
            //Console.WriteLine($"After typical Swap: o = {o}, z = {z}");
            #endregion

            #region Problem2
            //int[] arr = { 1, 2, 3, 4, 5 };
            //changeIndex0(arr);
            //Console.WriteLine("After Passing by value.");
            //foreach(int i in arr)
            //{
            //    Console.Write($"{i} ");
            //}
            //Console.WriteLine("\nAfter Passing by reference.");
            //changeIndex0ByRef(ref arr);
            //foreach (int i in arr)
            //{
            //    Console.Write($"{i} ");
            //}
            /*
                passing reference types by value and passing them by reference have the same behavior, but the difference is what
                happened in heap, Passing by value is creating a copy of reference of that type and store it in another place in stack,
                So any change will be noticed and also reassigning the reference to another object will not be noticed outside the function.

                Passing by reference is passing the address of that reference to the function, so any change will be noticed and also reassigning 
                the reference to another object will be noticed outside the function.
                */
            #endregion

            #region Problem3
            //Console.WriteLine("Enter two numbers!");
            //int.TryParse(Console.ReadLine(), out int x);
            //int.TryParse(Console.ReadLine(), out int y);
            //int sum, sub;
            //SumSub(x, y, out sum, out sub);
            //Console.WriteLine($"Sum: {sum}, Subtraction: {sub}");
            #endregion

            #region Problem4
            //Console.Write("Enter any number: ");
            //int.TryParse(Console.ReadLine(), out int num);
            //int sum = SumOfIntDigits(num);
            //Console.WriteLine($"Sum of this number {num} digits = {sum}");
            #endregion

            #region Problem5
            //Console.Write("Enter number to check if it's prime or not: ");
            //int.TryParse(Console.ReadLine(), out int number);
            //Console.WriteLine(IsPrime(number));
            #endregion

            #region Problem6
            //int[] arr = { 2,4,7,4,5,8,0};
            //int max, min;
            //MinMax(arr, out min, out max);
            //Console.WriteLine($"Min: {min}, max = {max}");
            #endregion

            #region Problem7
            //Console.Write("Enter a number: ");
            //int.TryParse(Console.ReadLine(), out int n);
            //double fac = Factorial(n);
            //Console.WriteLine(fac);
            #endregion

            #region Problem8
            //Console.Write("Enter a word: ");
            //string word = Console.ReadLine();
            //Console.Write("Enter the index of the letter u wanna change: ");
            //int.TryParse(Console.ReadLine(), out int index);
            //Console.Write("Enter the new letter: ");
            //char.TryParse(Console.ReadLine(), out char letter);
            //string newword = ChangeChar(word, index, letter);
            //Console.WriteLine(newword);
            #endregion

            #region Problem9
            //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, };
            //int sum = arr.Sum();
            //Console.WriteLine(sum);
            #endregion

            #region Problem10
            //int[] arr = { 1, 9, 6 };
            //int[] arr2 = { 7, 3, 10 };
            //int[] result = new int[arr.Length + arr2.Length];
            //Array.Copy(arr, result, arr.Length);
            //Array.Copy(arr2, 0, result, arr.Length, arr2.Length);
            //Array.Sort(result);
            //foreach (int i in result)
            //{
            //    Console.Write($"{i} ");
            //}
            #endregion

            #region Problem11
            //int[] arr = { 1, 2, 4, 2, 4, 6, 3, 1, 4, 7, 3, 2, 4, 6, 4, 2, 3, 5 };
            //int[] distinct = arr.Distinct().ToArray();
            //int[] count = new int[distinct.Length];
            //for (int i = 0; i < distinct.Length; i++)
            //{
            //    int sum = 0;
            //    for (int j = 0; j < arr.Length; j++)
            //    {
            //        if (distinct[i] == arr[j])
            //        {
            //            sum++;
            //        }
            //        count[i] = sum;
            //    }
            //}
            //for (int i = 0; i < distinct.Length; i++)
            //{
            //    Console.WriteLine($"{distinct[i]}: {count[i]} times");
            //}
            #endregion

            #region Problem12
            //int[] arr = { 4, 7, 2, 1, 9, 5, 0, 8 };
            //Console.WriteLine($"Max = {arr.Max()}, Min = {arr.Min()}");
            #endregion

            #region Problem13
            //int[] arr = { 1, 10, 8, 3, 2, 0, 6, 4, 7, 9, 5 };
            //Array.Sort(arr);
            //Console.WriteLine($"Second largest number is: {arr[arr.Length - 2]}");
            #endregion

            #region Problem14
            //int[] arr = new int[12];
            //for(int i = 0; i < arr.Length; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int num);
            //    arr[i] = num;
            //}
            //int[] distinct = arr.Distinct().ToArray();
            //Array.Sort(distinct);
            //List<int> distances = new List<int>();
            //for (int i = 0; i< distinct.Length; i++)
            //{
            //    int distance = Array.IndexOf(arr , distinct[i]);
            //    int intermediate = distance;
            //    for(int j = distance; j < arr.Length; j++)
            //    {
            //        if (arr[j] == arr[distance])
            //        {
            //            intermediate = j;
            //        }
            //    }
            //    int diff = intermediate - distance;
            //    distances.Add(diff-1);
            //}
            //int win_index = distances.IndexOf(distances.Max());
            //Console.WriteLine($"The max distances is {distances.Max()} for number {distinct[win_index]}");
            #endregion

            #region Problem15
            //string str = Console.ReadLine();
            //string[] words = str.Split(' ').ToArray();
            //for(int i = words.Length-1; i >= 0; i--)
            //{
            //    Console.Write(words[i] + " ");
            //}
            #endregion

            #region Problem16
            //int[,] arr1 = new int[2, 3];
            //int[,] arr2 = new int[2, 3];
            //Console.WriteLine("Enter elements of first 2x3 Array:");
            //for(int i = 0; i < arr1.GetLength(0); i++)
            //{
            //    for(int j = 0; j < arr1.GetLength(1); j++)
            //    {
            //        int.TryParse(Console.ReadLine(), out int num);
            //        arr1[i, j] = num;
            //    }
            //}
            //Array.Copy(arr1, arr2, arr1.Length);
            //for (int i = 0; i < arr1.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr1.GetLength(1); j++)
            //    {
            //        Console.Write($"{arr2[i,j]} ");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region Problem17
            //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //Array.Reverse(arr);
            //foreach (int i in arr)
            //{
            //    Console.Write(i + " ");
            //}
            #endregion
        }
    }
}
