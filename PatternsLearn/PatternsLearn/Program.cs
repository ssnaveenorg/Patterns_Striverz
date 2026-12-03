//int n = 5;
//int start = 1;
//for (int i = 0; i < n; i++)
//{
//    if (i % 2 == 0) { start = 1; }
//    else { start = 0; }
//    for (int j = 0; j <= i; j++)
//    {
//        Console.Write(start);
//        start = 1 - start;
//    }
//    Console.WriteLine();
//}

//int n = 5;
//int space = 2 * (n - 1);
//for (int i = 1; i <= n; i++)
//{
//    for(int j = 1; j <=i; j++)
//    {
//        Console.Write(j);
//    }
//    for (int j = 1; j <= space; j++)
//    {
//        Console.Write(" ");
//    }
//    for (int j = i; j>=1; j--)
//    {
//        Console.Write(j);
//    }
//    Console.WriteLine();
//    space = space - 2;
//}

//int n = 5;
//int number = 1;
//for(int i=1; i<=n;i++)
//{
//    for(int j = 1; j<=i; j++)
//    {
//        Console.Write(number);
//        number++;
//    }
//    Console.WriteLine();

//}

//int n = 5;
//for(int i = 0; i < n; i++)
//{
//    for (char c = 'A'; c<='A'+(n-i-1);c++)
//    {
//        Console.Write(c);
//    }
//    Console.WriteLine();
//}

//int n = 5;
//for (int i = 0; i < n; i++)
//{
//    char A = (char)'A';
//    int breakpoint = (2 * i + 1) / 2;
//    for (int j = 0; j < n-i-1; j++)
//    {
//        Console.Write("");
//    }
//    for (int j = 0; j <= 2 * i + 1; j++)
//    {
//        Console.Write(A);
//        if(j<=breakpoint)
//        {
//            A++;
//        }
//        else
//        {
//            A--;
//        }
//    }
//    for (int j = 0; j < n - i - 1; j++)
//    {
//        Console.Write("");
//    }
//    Console.WriteLine();
//}

//1) //Given an integer n. You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:

//*****
//*****
//*****
//*****
//*****
int n = 5;
for (int i = 1; i <= n; i++)
{
    for (int j = 1; j <= n; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}