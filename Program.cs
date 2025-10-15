namespace LeetCode_3516
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter x");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter y");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter z");
            int c = int.Parse(Console.ReadLine());

            Console.WriteLine("The Answer:");
            // 範例呼叫
            int result = FindClosest(3, 5, 4);
            Console.WriteLine(result);
            Console.Read();
        

            // 回傳值 int
            int FindClosest(int x, int y, int z)
            {
                // 1. 輸入
                int dX = x - z;
                int dY = y - z;

                // 2. 處理
                if (dX < 0) dX = -dX;
                if (dY < 0) dY = -dY;

                // 3. 輸出
                if (dX < dY)
                {
                    return 1;
                }
                else if (dX > dY)
                {
                    return 2;
                }
                else
                {
                    return 0;
                }
            }




        }
    }
}
