namespace digui
{
    struct student
    {
        public int id;
        public string name;

        public student(int id,string name)
        {
            this.id = id;
            this.name = name;
        }
    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
            Random r = new Random();
            int[] arr = new int[20];
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = r.Next();
            }

            int index;
            int temp;
            for (int i = 0;i < arr.Length;i++)
            {
                index = 0;
                for(int j = 0;j<arr.Length-i;j++)
                {
                    if (arr[index] <  arr[j])
                    { 
                        index = j;
                    }
                }
                if(index != arr.Length-i-1)
                {
                    temp = arr[index];
                    arr[index] = arr[arr.Length-i-1];
                    arr[arr.Length - i - 1] = temp;
                }
            }

        }
    }
}
