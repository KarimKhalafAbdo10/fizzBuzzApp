using System;
using System.Collections.Generic;
using System.Text;

namespace FizzBuzzApp
{

    /// <summary>
    /// Detects and replaces words with Fizz, Buzz, or FizzBuzz
    /// based on their positions in the input string.
    /// </summary>

    public class FizzBuzzDetector
    {
        /// <summary>
        /// Processes the input string and replaces:
        /// Every 3rd word with "Fizz".
        /// Every 5th word with "Buzz".
        /// Every 15th word with "FizzBuzz".
        ///
        /// Spaces and special characters are preserved
        /// and are not counted as words.
        /// </summary>
        /// <param name="input">The input string to process.</param>
        /// <returns>
        /// A FizzBuzzResult containing the modified string
        /// and the number of each type of replacement.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the input is null.
        /// </exception>
        public FizzBuzzResult GetOverlappings(string input)
        {
            // Check if the input is null.
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            StringBuilder result = new StringBuilder();

            // Initialize word and replacement counters.
            int wordCount = 0;
            int fizzCount = 0;
            int buzzCount = 0;
            int fizzBuzzCount = 0;

            int i = 0;

            // Read the input string character by character.
            while (i < input.Length)
            {
                // Preserve spaces and special characters.
                if (!char.IsLetterOrDigit(input[i]))
                {
                    result.Append(input[i]);
                    i++;
                    continue;
                }

                // Save the starting position of the word.
                int start = i;

                // Read the complete word.
                while (i < input.Length)
                {
                    // Continue if the character is a letter or digit.
                    if (char.IsLetterOrDigit(input[i]))
                    {
                        i++;
                    }
                    // Allow apostrophes inside words, such as "It's".
                    else if (input[i] == '\'' &&
                             i > start &&
                             i + 1 < input.Length &&
                             char.IsLetterOrDigit(input[i - 1]) &&
                             char.IsLetterOrDigit(input[i + 1]))
                    {
                        i++;
                    }
                    // Stop when the word ends.
                    else
                    {
                        break;
                    }
                }

                // Increment the word counter.
                wordCount++;

                // Check FizzBuzz first because 15 is divisible by 3 and 5.
                if (wordCount % 15 == 0)
                {
                    result.Append("FizzBuzz");
                    fizzBuzzCount++;
                }
                // Replace every third word with Fizz.
                else if (wordCount % 3 == 0)
                {
                    result.Append("Fizz");
                    fizzCount++;
                }
                // Replace every fifth word with Buzz.
                else if (wordCount % 5 == 0)
                {
                    result.Append("Buzz");
                    buzzCount++;
                }
                else
                {
                    // Keep the original word if no replacement is needed.
                    for (int j = start; j < i; j++)
                    {
                        result.Append(input[j]);
                    }
                }
            }

            // Return the output and replacement counts.
            return new FizzBuzzResult
            {
                Output = result.ToString(),
                FizzCount = fizzCount,
                BuzzCount = buzzCount,
                FizzBuzzCount = fizzBuzzCount
            };



        }
    }   }
