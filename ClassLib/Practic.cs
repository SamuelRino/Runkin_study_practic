namespace ClassLib
{
    public static class Practic
    {
        public static bool FirstTask(int x)
        {
            if (Math.Abs(x) < 9 || Math.Abs(x) > 99) throw new ArgumentException("Передача не двузначного числа");
            if (Math.Abs(x) % 10 % 2 == 0) return true;
            return false;
        }

        public static int SecondTask(int a, int b, int c)
        {
            int sum = 0;
            int[] mas = [a, b, c];
            foreach (int i in mas)
            {
                if (i > 5) sum+=i;
            }
            return sum; 
        }

        public static int ThirdTask(int[] mas, out int[] deviation)
        {
            deviation = new int[mas.Length];
            int max = int.MinValue;
            foreach (int i in mas)
            {
                if (i > max)
                {
                    max = i;
                }
            }

            for (int i = 0; i < mas.Length; i++)
            {
                deviation[i] = max - mas[i];
            }

            return max;
        }

        public static void FourthTask(ref int[,] A)
        {
            int rowMax = 0;
            int rowMin = 0;
            int max = int.MinValue;
            int min = int.MaxValue;

            for (int N = 0; N < A.GetLength(0); N++)
            {
                for (int M = 0; M < A.GetLength(1); M++)
                {
                    if (A[N,M] > max)
                    {
                        rowMax = N;
                        max = A[N,M];
                    }
                    if (A[N,M] < min)
                    {
                        rowMin = N;
                        min = A[N,M];
                    }
                }
            }
            
            if (rowMax != rowMin)
            {
                for (int M = 0; M < A.GetLength(1); M++)
                {
                    (A[rowMin, M], A[rowMax, M]) = (A[rowMax, M], A[rowMin, M]);
                }
            }
        }
    }
}
