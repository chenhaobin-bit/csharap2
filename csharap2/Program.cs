namespace csharap2
{
    /// <summary>
    /// qq状态说明
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 一维数组
            // int[] arr1 = new int[5] { 1, 2, 3, 4, 5 };
            // for (int i = 0; i < arr1.Length; i++)
            // {
            //     Console.WriteLine(arr1[i]);
            // }
            // int[] arr2 = new int[6];
            // for (int i = 0; i < arr1.Length; i++)
            // {
            //     arr2[i] = arr1[i];
            // }
            // arr1 = arr2;
            // for (int i = 0; i < arr1.Length; i++)
            // {
            //     Console.WriteLine(arr1[i]);
            // }

            #endregion
            #region 二维数组
            int[,] cc = new int[3, 3];
            //数组的长度获取
            Console.WriteLine(cc.GetLength(0));
            Console.WriteLine(cc.GetLength(1));
            #endregion
        }
    }
}
