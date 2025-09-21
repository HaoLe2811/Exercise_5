internal class Program
{
    private static void Main(string[] args)
    {
        ex01();
        Console.WriteLine();
        ex02();
        Console.WriteLine();
        ex03();
    }
    static void ex01()
    {
        int N = 20;
        Random rand = new Random();
        int[] a = new int[N];
        for (int i = 0; i < N; i++)
        {
            a[i] = rand.Next(1, 100);
        }
        viet_ra(a);
        Console.WriteLine($"\nTrung binh tong cua mang la: {Avg(a)}\n");
        Console.Write("Nhap so can tim: ");
        int x = 0;
        while (!int.TryParse(Console.ReadLine(), out x))
        {
            Console.Write("Ky tu ko hop le, vui long nhap lai: ");
        }
        int[] foundIndices = Find_index(a, x);
        if (foundIndices.Length == 0)
        {
            Console.WriteLine($"Khong tim thay so {x} trong mang");
        }
        else
        {
            Console.WriteLine($"Tim thay {foundIndices.Length} so {x} trong mang");
        }
        for (int i = 0; i < foundIndices.Length; i++)
        {
            Console.WriteLine($"So {x} thu {i + 1} tai vi tri {foundIndices[i] + 1}");
        }
        Console.WriteLine();
        Console.Write("Nhap so can xoa: ");
        while (!int.TryParse(Console.ReadLine(), out x))
        {
            Console.Write("Ky tu ko hop le, vui long nhap lai: ");
        }
        a = Remove(a, x);
        if (a.Length == N)
        {
            Console.WriteLine($"Khong tim thay so {x} trong mang de xoa");
        }
        else
        {
            Console.WriteLine($"Mang sau khi da xoa {a.Length} so {x} la: ");
        }
        viet_ra(a);
        Console.WriteLine();
        int maxx = int.MinValue;
        int minx = int.MaxValue;
        Find_max_min(a, ref maxx, ref minx);
        Console.WriteLine($"Max = {maxx}, Min = {minx}\n");
        reverse(a);
        Console.WriteLine($"Mang sau khi dao nguoc la: ");
        viet_ra(a);
        int[] duplicates = find_duplicate(a);
        if (duplicates.Length == 0)
        {
            Console.WriteLine($"\nKhong co gia tri bi lap trong mang");
        }
        else
        {
            Console.WriteLine($"\nCac gia tri bi lap trong mang la: ");
            for (int i = 0; i < duplicates.Length; i++)
            {
                Console.Write(duplicates[i] + " ");
            }
        }
        int[] noDuplicates = remove_duplicate(a);
        Console.WriteLine($"\n\nMang sau khi loai bo cac gia tri bi lap la: ");
        viet_ra(noDuplicates);

    }
    static int[] remove_duplicate(int[] a)
    {
        List<int> noDuplicate = new List<int>();
        for(int i=0;i<a.Length;i++)
        {
            if(!noDuplicate.Contains(a[i]))
            {
                noDuplicate.Add(a[i]);
            }
        }
        return noDuplicate.ToArray();
    }
    static int[] find_duplicate(int[] a)
    {
        List<int> duplicate = new List<int>();
        for(int i=0;i<a.Length-1;i++)
        {
            for(int j=i+1;j<a.Length;j++)
            {
                if(a[i]==a[j] && !duplicate.Contains(a[i]))
                {
                    duplicate.Add(a[i]);
                }
            }
        }
        return duplicate.ToArray();
    }
    static int[] reverse(int[] a)
    {
        for(int i=0;i<a.Length/2;i++)
        {
            swap(ref a[i],ref a[a.Length-i-1]);
        }
        return a;
    }
    static void swap(ref int a,ref int b)
    {
        int temp = a;
        a=b;
        b=temp;
    }
    static void Find_max_min(int [] a,ref int max,ref int min)
    {
        max = a[0];
        min = a[0];
        for(int i=1;i<a.Length;i++)
        {
            if(a[i]>max)
            {
                max=a[i];
            }
            if(a[i]<min)
            {
                min=a[i];
            }
        }
    }
    static int[] Remove(int[] a,int x)
    {
        List<int> newList = new List<int>();
        for(int i=0;i<a.Length;i++)
        {
            if(a[i]!=x)
            {
                newList.Add(a[i]);
            }
        }
        return newList.ToArray();
    }
    static int[] Find_index(int[] a,int x)
    {
        List<int> allfind = new List<int>();
        for (int i=0;i<a.Length;i++)
        {
            if(a[i]==x)
            {
                //Console.WriteLine("So " + x + " o vi tri thu " + i);
                //return;
                allfind.Add(i);
            }
        }
        return allfind.ToArray();
    }
    static double Avg(int[] a)
    {
        double sum = 0;
        for (int i = 0; i < a.Length; i++)
        {
            sum += a[i];
        }
        return sum/a.Length;
    }
    static void viet_ra(int[] a)
    {
        for(int i=0;i<a.Length;i++)
        {
            Console.Write(a[i]+" ");
        }
        Console.WriteLine();
    }
    static void ex02()
    {
        Console.WriteLine("Nhap 10 so sau do sort");
        int N=10;
        int[] a = new int[N];
        for(int i=0;i<N;i++)
        {
            Console.Write($"Nhap so thu {i+1}: ");
            while (!int.TryParse(Console.ReadLine(), out a[i]))
            {
                Console.Write("Ky tu ko hop le, vui long nhap lai: ");
            }
        }
        Console.WriteLine("Mang truoc khi sap xep: ");
        viet_ra(a);
        Console.WriteLine("Mang sau khi sap xep tang dan: ");
        bubble_sort_increase(a, N);
        viet_ra(a);
        Console.WriteLine("Mang sau khi sap xep giam dan: ");
        bubble_sort_decrease(a, N);
        viet_ra(a);
    }
    static void bubble_sort_decrease(int[] a,int n)
    {
        for(int i=0;i<n-1;i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (a[j] < a[j+1])
                {
                    swap(ref a[j],ref a[j+1]);
                }
            }
        }
    }
    static void bubble_sort_increase(int[] a,int n)
    {
        for(int i=0;i<n-1;i++)
        {
            for(int j=0;j<n-i-1;j++)
            {
                if(a[j]>a[j+1])
                {
                    swap(ref a[j],ref a[j+1]);
                }
            }
        }
    }
    static void ex03()
    {
        Console.Write("Nhap mot chuoi ky tu bat ky: ");
        string s = Console.ReadLine();
        Console.Write("Ky tu ban can tim la: ");
        char x = ' ';
        while (!char.TryParse(Console.ReadLine(), out x))
        {
            Console.Write("Ky tu ko hop le, vui long nhap lai: ");
        }
        if (linear_search(s, x))
        {
            Console.WriteLine($"Ky tu {x} co trong chuoi tren");
        }
        else
            Console.WriteLine($"Ky tu {x} khong co trong chuoi tren");
    }
    static bool linear_search(string s,char x)
    {
        foreach (char c in s)
        { 
            if(c==x)
            {
                return true;
            }
        }
        return false;
    }
}