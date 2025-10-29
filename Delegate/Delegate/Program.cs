namespace Delegate
{
    public class Program
    {
        //public delegate bool CheckNums(int num);
        public delegate void ChangeString(string str);


        public static void Main(string[] args)
        {
            //Stack<string> stack = new();

            //stack.Push("Welcome");
            //stack.Push("Papa101");
            //stack.Push("Hi");

            //foreach (var item in stack)
            //{
            //    Console.WriteLine(item);
            //}

            //Queue<int> queue = new();

            //queue.Enqueue(0);
            //queue.Enqueue(100);
            //queue.Enqueue(89);

            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}

            //Dictionary<object, object> dictionary = new();

            //dictionary.Add(2, "Baki");
            //dictionary.Add("Tel", "+994555555555");
            //dictionary.Add("Email", "test@gmail.com");

            //foreach (KeyValuePair<string, string> item in dictionary)
            //{
            //    Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            //}

            //Console.WriteLine(dictionary[2]);
            List<string> names = new List<string> { "Ayhan", "Ismail", "Nesib", "Qedir", "Oktay" };
            Predicate<string> filter = s => s.StartsWith("N");
            List<string> filtered = FilterList(filter, names);

            foreach (var name in filtered)
            {
                Console.WriteLine(name);
            }
            #region Delegate
            //int[] nums = { 2, 5, 9, 2, 3, 6 };

            //Console.WriteLine(CheckAndSumNum(CheckOdd, nums));
            //Console.WriteLine(CheckAndSumNum(CheckEven, nums));
            //Console.WriteLine(CheckAndSumNum(CheckGreaterFive, nums));

            //List<int> list = new() { 1, 2, 3, 9, 5, 3 };

            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}

            //var result = list.FindAll(m => m == 3 && m > 4);

            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}

            //Test();


            //StringToUpper("Mahmud");
            //StringToLower("Mahmud");

            //ChangeStr(StrToUpper, "Aksin");
            //ChangeStr(StrToLower, "Aksin");

            //ChangeString changeString = new(StrToLower);
            //changeString.Invoke("Aslan");

            //ChangeString changeString = StrToUpper;
            //changeString += StrToLower;

            //changeString("Gulare");

            //changeString += delegate (string s)
            //{
            //    Console.WriteLine(s.ToLower());
            //};

            #endregion
        }
        public static List<string> FilterList(Predicate<string> predicate, List<string> inputList)
        {
            List<string> result = new List<string>();
            foreach (var item in inputList)
            {
                if (predicate(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }
        #region Delegate
        //public static void StrToUpper(string text)
        //{
        //    Console.WriteLine(text.ToUpper());
        //}

        //public static void StrToLower(string text)
        //{
        //    Console.WriteLine(text.ToLower());
        //}

        //public static void ChangeStr(ChangeString match, string word)
        //{
        //    match(word);
        //}
        //public static void StringToUpper(string text)
        //{
        //    Console.WriteLine(text.ToUpper());
        //}

        //public static void StringToLower(string text)
        //{
        //    Console.WriteLine(text.ToLower());
        //}
        //public static void Test() => Console.WriteLine("Hello APA101");

        //public static bool CheckOdd(int number)
        //{
        //    return number % 2 != 0;
        //}

        //public static bool CheckEven(int number)
        //{
        //    return number % 2 == 0;
        //}

        //public static bool CheckGreaterFive(int number)
        //{
        //    return number > 5;
        //}

        //public static int CheckAndSumNum(Predicate<int> func, int[] arr)
        //{
        //    int sum = 0;

        //    foreach (var item in arr)
        //    {
        //        if (func(item))
        //        {
        //            sum += item;
        //        }
        //    }

        //    return sum;
        //}
        #endregion

    }
}