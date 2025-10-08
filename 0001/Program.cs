namespace _0001
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Console.WriteLine(Sum(1159)  )；

            string input;

            input = Console.ReadLine();

            input = Console.ReadLine() ?? "0";

            int r = Convert.ToInt32(input);



            int x = 10;
            int y = 2;
            //x++;
            y = x++;

            Console.WriteLine(x);
            Console.WriteLine(y);
            Console.ReadLine();


            string input1;

            input1 = Console.ReadLine();

            int k = Convert.ToInt32(input1);


            Console.WriteLine(Sum(r, k));


            //LeetCode 2235
            int Sum(int num1, int num2)
            {

                int towNum;
                towNum = num1 + num2;

                int result;
                result = towNum;

                return result;
            }
            //LeetCode 2651
            int FindDelayedArrivalTime(int arrivalTime, int delayedTime) {
                //return(arrivalTime + delayedTime )%24;
                //1.輸入
                //arrivalTime , delayedTime



                //2.處理
                int comput;

                comput = arrivalTime + delayedTime;
                comput = comput % 24;
                comput %= 24;

                //3.輸出
                int result;

                result = comput;

                return result;

            }
        }
    }
}