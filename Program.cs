namespace C_sharp_course_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var numbers = new[] { 5, 8, 12, 36, 47 };
            var number1 = new[] { 5, 12, 8, 9, 21, 53 };



            //Length
            Console.WriteLine(numbers.Length);

            //IndexOf()
            var index = Array.IndexOf(numbers, 36);
            Console.WriteLine(index);

            //Clear()
            Array.Clear(numbers, 0, 4);

            Console.WriteLine("Effect of clear(): ");

            foreach(var number in numbers)
            {
                Console.WriteLine(number);
            }


            //Copy()
            int[] another = new int[5];
            Array.Copy(numbers, another, 5);
            Console.WriteLine("Effect of copy: ");

            foreach (var item in numbers)
            {
                Console.WriteLine(item);
            }


            //Sort()
            Array.Sort(numbers);
            Console.WriteLine("Effect of sort: ");

            foreach (var n in number1)
            {
                Console.WriteLine(n);
            }

            //Reverse()
            Array.Reverse(numbers);
            Console.WriteLine("Effect of reverse: ");
            foreach (var  a in numbers)
            {
                Console.WriteLine(a);
            }
        }
    }
}
