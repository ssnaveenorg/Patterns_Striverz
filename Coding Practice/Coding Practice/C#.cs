using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Text;

namespace Coding_Practice
{
    public class C_
    {
        //1) Reverse a string
        public static void ReverseString(string input = "")
        {
            //string result = string.Empty;

            //Passing input.Length sets the initial capacity of the StringBuilder buffer to the exact number of characters in input
            StringBuilder stringBuilder = new StringBuilder(input.Length);

            for (int i = input.Length - 1; i >= 0; i--)
            {
                //Each iteration reads the old result, creates a brand-new string in memory with the added character, and leaves the old string behind for garbage collection
                // leading to O(n^2)
                //result += input[i]

                //Characters are written directly into a mutable internal character buffer. Only one final string is created when you call result.ToString()
                stringBuilder.Append(input[i]);
            }

            Console.Write(stringBuilder);
        }

    }
}
