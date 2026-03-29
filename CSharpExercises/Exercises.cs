/*
 * Copyright 2021 The MITRE Corporation. All Rights Reserved.
 */

using System;

namespace CSharpExercises
{
    // Enter the info below, then implement each function so that it passes
    // the unit test. Submit this file when you have completed the assignment.
    //
    // Name:
    // Date:
    // Class/Program:

    class Exercises
    {
        // Returns an empty array of length n.
        // Works for n >= 0.
        public int[] Exercise1(int n)
        {
            return new int[n];
        }

        // Returns an array containing the first n natural numbers.
        // Hint: the natural numbers are all of the integers in sequence,
        // starting at 1.
        // Works for n >= 0.
        public int[] Exercise2(int n)
        {
            int[] result = new int[n];

            for (int i = 0; i < n; i++)
            {
                result[i] = i + 1;
            }

            return result;
        }

        // Returns a 2D string array with n rows and m columns.
        // The value of each element is its "Battleship" coordinates.
        // E.g., the value of the element in the 4th row, 3rd column is "C4".
        // Works for n, m >= 0.
        public string[,] Exercise3(int n, int m)
        {
            string[,] result = new string[n, m];

            for (int row = 0; row < n; row++)
            {
                for (int col = 0; col < m; col++)
                {
                    result[row, col] = ((char)('A' + col)).ToString() + (row + 1);
                }
            }

            return result;
        }

        // Returns the arithmetic mean of array.
        // Returns 0 if array is empty.
        public double Exercise4(int[] array)
        {
            if (array.Length == 0)
            {
                return 0;
            }

            int sum = 0;

            for (int i = 0; i < array.Length; i++)
            {
                sum += array[i];
            }

            return (double)sum / array.Length;
        }

        // Returns n factorial (n!).
        // Works for n >= 0.
        public int Exercise5(int n)
        {
            int result = 1;

            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }

            return result;
        }

        // Adds a and b, and stores the sum in b without modifying a.
        public void Exercise6(ref int a, ref int b)
        {
            b = a + b;
        }

        // Returns array in reverse order without modifying the original.
        public int[] Exercise7(int[] array)
        {
            int[] result = new int[array.Length];

            for (int i = 0; i < array.Length; i++)
            {
                result[i] = array[array.Length - 1 - i];
            }

            return result;
        }

        // Removes every odd-indexed element from array.
        // E.g., [ 0, 1, 2, 3, 4 ] becomes [ 0, 2, 4 ].
        public void Exercise8(ref int[] array)
        {
            int[] result = new int[(array.Length + 1) / 2];

            for (int i = 0; i < result.Length; i++)
            {
                result[i] = array[i * 2];
            }

            array = result;
        }
    }
}