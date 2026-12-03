using System;
using System.Collections.Generic;
using System.Text;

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
    }
}
