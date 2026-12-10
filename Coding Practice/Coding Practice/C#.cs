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

        //12. Check Anagram
        //Check whether two strings contain the same characters with the same frequencies.
        public static void Anagram()
        {
            //First we check whether the character count matches
            //Then we store the first word in dict with frequency count of words
            //Then we check against second word if the char is present in first word
            //Also the char count should match
            string first = "listen";
            string second = "silent";

            Dictionary<char, int> frequency = new Dictionary<char, int>();
            if (first.Length != second.Length)
            {
                Console.WriteLine("Not Anagram");
                return;
            }
            foreach (char ch in first)
            {
                if (!frequency.ContainsKey(ch))
                {
                    frequency[ch]++;
                }
                else
                {
                    frequency[ch] = 1;
                }
            }
            foreach (char ch in second)
            {
                if (!frequency.ContainsKey(ch))
                {
                    Console.WriteLine("Not Anagram");
                    return;
                }
                frequency[ch]--;

                if (frequency[ch] < 0)
                {
                    Console.WriteLine("Not Anagram");
                    return;
                }
            }
            Console.WriteLine("Anagram");
        }

        //14. Fibonacci Series
        public static void Fibonacci()
        {
            int n = 10;
            int first = 0;
            int second = 1;
            for (int i = 0; i < n; i++)
            {
                int next = first + second;
                first = second;
                second = next;
                Console.WriteLine(next);
            }
        }

        //15. Check Prime Number
        public static void PrimeNumber()
        {
            int number = 7;
            bool isPrime = true;
            if (number < 2)
            {
                isPrime = false;
            }
            for (int i = 2; i < number; i++)
            {
                if (number % 2 == 0)
                {
                    isPrime = false;
                }
            }
            Console.Write(isPrime);
        }

        //Sort an array without Array.Sort()
        public static void arraySort()
        {
            int[] arr = { 50, 20, 40, 10, 30 };
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                int temp = arr[i];
                arr[i] = arr[minIndex];
                arr[minIndex] = temp;
            }

            Console.WriteLine(string.Join(", ", arr));
        }

        public static void SearchElementInArray()
        {
            int[] arr = { 50, 20, 40, 10, 30 };
            int target = 40;
            int index = -1;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == target)
                {
                    index = i;
                    break;
                }
            }
            Console.WriteLine("Index: " + index);
        }

        public static void MoveZerosToEnd()
        {
            int[] arr = { 0, 10, 0, 20, 30, 0, 40 };
            int index = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != 0)
                {
                    arr[index] = arr[i];
                    index++;
                }
            }

            while (index < arr.Length)
            {
                arr[index] = 0;
                index++;
            }

            Console.WriteLine(string.Join(", ", arr));
        }

        public static void AddElementinArray()
        {
            int[] arr = { 10, 20, 30, 40 };

            int position = 2;
            int value = 25;

            int[] result = new int[arr.Length + 1];

            for (int i = 0; i < position; i++)
            {
                result[i] = arr[i];
            }

            result[position] = value;

            for (int i = position; i < arr.Length; i++)
            {
                result[i + 1] = arr[i];
            }

            Console.WriteLine(string.Join(", ", result));
        }

        public static void RemoveElementinArray()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int position = 3;
            int[] result = new int[arr.Length - 1];
            for (int i = 0; i < position; i++)
            {
                result[i] = arr[i];
            }
            for (int j = position + 1; j < arr.Length; j++)
            {
                result[j - 1] = arr[j];
            }
            Console.WriteLine(string.Join(",", result));
        }
    }
}
