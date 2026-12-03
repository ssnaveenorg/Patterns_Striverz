using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PatternsLearn
{
    public class Pattern
    {
        //1) //Given an integer n. You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:

        //*****
        //*****
        //*****
        //*****
        //*****
        public static void PrintPattern1(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:
        //*
        //**
        //***
        //****
        //*****
        public static void PrintPattern2(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:
        //1
        //12
        //123
        //1234
        //12345
        public static void PrintPattern3(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j);
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below
        //1
        //22
        //333
        //4444
        //55555
        public static void PrintPattern4(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(i);
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:
        //*****
        //****
        //***
        //**
        //*

        //n - i + 1
        public static void PrintPattern5(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n - i + 1; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:
        //12345
        //1234
        //123
        //12
        //1

        // n - i + 1
        public static void PrintPattern6(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n - i + 1; j++)
                {
                    Console.Write(j);
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:
        //    *
        //   ***
        //  *****
        // *******
        //*********

        //n - i
        //2 * i - 1
        public static void PrintPattern7(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int i = 1; i <= n; i++)
            {
                for (int s = 1; s <= n - i; s++)
                {
                    Console.Write(" ");
                }
                for (int j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:

        //*********
        // *******
        //  *****
        //   ***
        //    *

        //i - 1
        //2 * (n - i) + 1
        public static void PrintPattern8(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int i = 1; i <= n; i++)
            {
                for (int s = 1; s <= i - 1; s++)
                {
                    Console.Write(" ");
                }
                for (int j = 1; j <= 2 * (n - i) + 1; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:

        //    * 
        //   ***
        //  *****
        // *******
        //*********
        //*********
        // *******
        //  *****
        //   ***
        //    *

        //n - i
        //2 * i - 1
        //i - 1
        //2 * (n - i) + 1
        public static void PrintPattern9(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            // Top half: upright pyramid
            for (int i = 1; i <= n; i++)
            {
                for (int s = 1; s <= n - i; s++)
                {
                    Console.Write(" ");
                }
                for (int j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            // Bottom half: inverted pyramid
            for (int i = 1; i <= n; i++)
            {
                for (int s = 1; s <= i - 1; s++)
                {
                    Console.Write(" ");
                }
                for (int j = 1; j <= 2 * (n - i) + 1; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:
        //*
        //**
        //***
        //****
        //*****
        //****
        //***
        //**
        //*

        //2 * n - 1
        public static void PrintPattern10(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int i = 1; i <= 2 * n - 1; i++)
            {
                int stars = i;
                if (i > n)
                {
                    stars = 2 * n - i;
                }

                for (int j = 1; j <= stars; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:
        //1 
        //0 1 
        //1 0 1 
        //0 1 0 1 
        //1 0 1 0 1

        public static void PrintPattern11(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int row = 1; row <= n; row++)
            {
                int bit = (row % 2 == 1) ? 1 : 0;

                for (int col = 1; col <= row; col++)
                {
                    Console.Write(bit + " ");
                    bit = 1 - bit;
                }
                Console.WriteLine();
            }
        }

        //        Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:

        //1        1
        //12      21
        //123    321
        //1234  4321
        //1234554321

        public static void PrintPattern12(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int i = 1; i <= n; i++)
            {
                // 1. Left numbers: 1 to i
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j);
                }

                // 2. Middle spaces: 2 * (n - i)
                int spaces = 2 * (n - i);
                for (int j = 1; j <= spaces; j++)
                {
                    Console.Write(" ");
                }

                // 3. Right numbers: i down to 1
                for (int j = i; j >= 1; j--)
                {
                    Console.Write(j);
                }

                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:
        //1 
        //2 3 
        //4 5 6 
        //7 8 9 10 
        //11 12 13 14 15

        public static void PrintPattern13(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            int num = 1; // Start with 1
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(num + " ");
                    num++; // Increment the number for the next position
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:

        //A
        //AB
        //ABC
        //ABCD
        //ABCDE

        public static void PrintPattern14(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int row = 0; row < n; row++)
            {
                for (int col = 0; col <= row; col++)
                {
                    char ch = (char)('A' + col);
                    Console.Write(ch);
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:

        //ABCDE
        //ABCD
        //ABC
        //AB
        //A

        public static void PrintPattern15(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int row = 0; row < n; row++)
            {
                for (int col = 0; col < n - row; col++)
                {
                    char ch = (char)('A' + col);
                    Console.Write(ch);
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:

        //A
        //BB
        //CCC
        //DDDD
        //EEEEE

        public static void PrintPattern16(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int row = 0; row < n; row++)
            {
                char ch = (char)('A' + row);
                for (int col = 0; col <= row; col++)
                {
                    Console.Write(ch);
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:

        //    A
        //   ABA
        //  ABCBA
        // ABCDCBA
        //ABCDEDCBA

        public static void PrintPattern17(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int row = 0; row < n; row++)
            {
                // Print leading spaces
                for (int s = 0; s < n - row - 1; s++)
                {
                    Console.Write(" ");
                }
                // Print increasing characters
                for (int col = 0; col <= row; col++)
                {
                    char ch = (char)('A' + col);
                    Console.Write(ch);
                }
                // Print decreasing characters
                for (int col = row - 1; col >= 0; col--)
                {
                    char ch = (char)('A' + col);
                    Console.Write(ch);
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:
        //E
        //D E
        //C D E
        //B C D E
        //A B C D E

        //'A' + (n - 1 - row + col)
        public static void PrintPattern18(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int row = 0; row < n; row++)
            {
                for (int col = 0; col <= row; col++)
                {
                    char ch = (char)('A' + (n - 1 - row + col));
                    Console.Write(ch + " ");
                }
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:

        //**********
        //****  ****
        //***    ***
        //**      **
        //*        *
        //*        *
        //**      **
        //***    ***
        //****  ****
        //**********

        public static void PrintPattern19(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            // Top half: stars shrink (n -> 1), spaces grow (0 -> 2*n - 2)
            for (int row = 0; row < n; row++)
            {
                int stars = n - row;
                int spaces = 2 * row;

                for (int j = 0; j < stars; j++) Console.Write("*");
                for (int j = 0; j < spaces; j++) Console.Write(" ");
                for (int j = 0; j < stars; j++) Console.Write("*");
                Console.WriteLine();
            }

            // Bottom half: stars grow (1 -> n), spaces shrink (2*n - 2 -> 0)
            for (int row = 0; row < n; row++)
            {
                int stars = row + 1;
                int spaces = 2 * (n - row - 1);

                for (int j = 0; j < stars; j++) Console.Write("*");
                for (int j = 0; j < spaces; j++) Console.Write(" ");
                for (int j = 0; j < stars; j++) Console.Write("*");
                Console.WriteLine();
            }
        }

        //Given an integer n.You need to recreate the pattern given below for any value of N. Let's say for N = 5, the pattern should look like as below:

        //*****
        //*   *
        //*   *
        //*   *
        //*****

        public static void PrintPattern20(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Please enter a positive integer");
                return;
            }
            for (int row = 0; row < n; row++)
            {
                for (int col = 0; col < n; col++)
                {
                    if (row == 0 || row == n - 1 || col == 0 || col == n - 1)
                    {
                        Console.Write("*");
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
        }


    }
}
