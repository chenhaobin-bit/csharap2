namespace housework1
{
    internal class Program
    {
        #region 函数集合体
        static int Zz(int a, int b)
        {
            if (a > b)
            {
                return a;
            }
            else
            {
                return b;
            }
        }
        static int Sum(params int[] arr)
        {
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            return sum;
        }
        #endregion
        static void Main(string[] args)
        {
            #region 练习1
            //int[] arr2 = new int[100];
            //for (int i = 0; i < arr2.Length; i++)
            //{
            //    arr2[i] = i;
            //}
            //for (int i = 0; i < arr2.Length / 2; i++)
            //{
            //    int temp = arr2[i];
            //    arr2[i] = arr2[arr2.Length - 1 - i];
            //    arr2[arr2.Length - 1 - i] = temp;
            //}
            //for (int i = 0; i < arr2.Length; i++)
            //{
            //    Console.WriteLine(arr2[i]);
            //}
            #endregion

            #region 练习二
            //int[,] a = new int[100, 100];
            //int c = 1;
            //for (int i = 0; i < a.GetLength(0); i++)
            //{
            //    for (int j = 0; j < a.GetLength(1); j++)
            //    {
            //        a[i, j] = c;
            //        c++;
            //        Console.Write(a[i, j] );
            //    }
            //}
            //int[,] a = new int[4,4];
            //Random r= new Random();
            //for(int i = 0; i < a.GetLength(0); i++)
            //{
            //    for(int j = 0; j < a.GetLength(1); j++)
            //    {
            //        a[i, j] = (i >= j) ? r.Next(0,10) : 0;
            //    }
            //}

            //for (int i = 0; i < a.GetLength(0); i++)
            //{
            //    for (int j = 0; j < a.GetLength(1); j++)
            //    {   
            //        Console.Write(a[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region 函数
            int z = Sum(1, 2, 3, 4, 5, 6, 7, 8, 9, 0);
            Console.WriteLine(z);
            #endregion
        }
    }
}
