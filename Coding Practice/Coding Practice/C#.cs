using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Coding_Practice
{
    public class CodingPractice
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

        //2) Check Palindrome
        public static void CheckPalindrome(string input = "")
        {
            bool isPalindrome = true;
            int left = 0;
            int right = input.Length - 1;

            while (left < right)
            {
                if (input[left] != input[right])
                {
                    isPalindrome = false;
                    break;
                }
                left++;
                right--;
            }
            Console.WriteLine($"Input {input} is {(isPalindrome ? "Palindrome" : "Not Palindrome")}");
        }

        //3. Find Duplicate Characters
        public static void DuplicateCharacters(string input = "")
        {
            Dictionary<char, int> keyValuePairs = new Dictionary<char, int>();
            foreach (char ch in input)
            {
                if (keyValuePairs.ContainsKey(ch))
                {
                    keyValuePairs[ch]++;
                }
                else
                {
                    keyValuePairs[ch] = 1;
                }
            }
            foreach (var val in keyValuePairs)
            {
                if (val.Value > 1)
                {
                    Console.WriteLine(val.Key.ToString());
                }
            }
        }

        //4. First Non-Repeating Character
        public static void NonRepeatingCharacter(string input = "")
        {
            Dictionary<char, int> keyValuePairs = new Dictionary<char, int>();
            foreach (char ch in input.ToLower())
            {
                if (keyValuePairs.ContainsKey(ch))
                {
                    keyValuePairs[ch]++;
                }
                else
                {
                    keyValuePairs[ch] = 1;
                }
            }
            foreach (var x in input.ToLower())
            {
                if (keyValuePairs[x] == 1)
                {
                    Console.WriteLine(x);
                    break;
                }
            }
        }

        //5. Count Each Character
        public static void CountEachCharacter(string input = "")
        {
            Dictionary<char, int> keyValuePairs = new Dictionary<char, int>();
            foreach (char ch in input)
            {
                if (keyValuePairs.ContainsKey(ch))
                {
                    keyValuePairs[ch]++;
                }
                else
                {
                    keyValuePairs[ch] = 1;
                }
            }
            foreach (var x in keyValuePairs)
            {
                Console.WriteLine(x.Key + "= " + x.Value);
            }
        }

        //6. Reverse Words in a Sentence
        public static void ReverseWordsInSentence(string input = "")
        {
            string[] words = input.Split(" ");
            for (int i = words.Length - 1; i >= 0; i--)
            {
                Console.Write(words[i]);
                if (i != 0)
                {
                    Console.Write(" ");
                }
            }
        }

        //7. Find Largest and Smallest Number
        public static void LargestAndSmallestNumber()
        {
            int[] numbers = [5, 2, 9, 4, 7];
            int small = numbers[0];
            int large = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (small > numbers[i])
                {
                    small = numbers[i];
                }
                if (large < numbers[i])
                {
                    large = numbers[i];
                }
            }
            Console.WriteLine("Largest: " + large);
            Console.WriteLine("Smallest: " + small);
        }

        //8. Find Second Largest Number
        public static void SecondLargestNumber()
        {
            int[] input = [1, 3, 2, 5, 7, 10, 9];
            int large = int.MinValue;
            int secondLargest = int.MinValue;

            for (int i = 0; i < input.Length; i++)
            {
                int number = input[i];
                if (number > large)
                {
                    secondLargest = large;
                    large = number;
                }
                else if (number > secondLargest && number != large)
                {
                    secondLargest = number;
                }
            }
            Console.WriteLine("Large: " + large);
            Console.WriteLine("secondLargest: " + secondLargest);
        }

        //9. Remove Duplicate Elements 
        public static void RemoveDupliateNumbers()
        {
            int[] input = { 1, 2, 3, 2, 4, 1, 5 };

            var uniqueLINQ = input
                .GroupBy(x => x)
                .Select(g => g.Key);

            List<int> unique = new List<int>();
            foreach (int x in input)
            {
                if (!unique.Contains(x))
                {
                    unique.Add(x);
                }
            }
            foreach (int number in unique)
            {
                Console.Write(number);
            }
        }

        //10. Find Missing Number
        public static void FindMissingNumber()
        {
            int[] numbers = { 1, 2, 3, 5, 6 };
            int n = numbers.Length + 1;
            int expected = n * (n + 1) / 2;
            int actualsum = 0;
            foreach (int number in numbers)
            {
                actualsum += number;
            }
            int missingNumber = expected - actualsum;
            Console.Write(missingNumber);
        }

        //10.1 Missing Alphabet
        public static void MissingAlphabet()
        {
            string input = "ABCDEFGHIJKLMNOPRSTUVWXYZ";
            int expectedSum = 0;
            int actualSum = 0;
            for (char ch = 'A'; ch <= 'Z'; ch++)
            {
                expectedSum += ch;
            }
            foreach (char ch in input)
            {
                actualSum += ch;
            }
            char missingCharacter = (char)(expectedSum - actualSum);
            Console.WriteLine("Missing Alphabet = " + missingCharacter);
        }

        //11. Find Duplicate Numbers
        public static void FindDuplicateNumbers()
        {
            int[] input = { 1, 2, 3, 2, 4, 1, 5 };
            List<int> unique = new List<int>();
            List<int> notunique = new List<int>();
            foreach (int x in input)
            {
                if (!unique.Contains(x))
                {
                    unique.Add(x);
                }
                else if (unique.Contains(x) && !notunique.Contains(x))
                {
                    notunique.Add(x);
                }
            }
            foreach (int number in notunique)
            {
                Console.Write(number + " ");
            }
        }
    }
}
