using System;
using System.Collections.Generic;
using System.Text;

namespace FizzBuzzApp
{ /// <summary>
  /// Holds the result of processing an input string.
  /// Contains the transformed text and the counts of replacements.
  /// </summary>
    public class FizzBuzzResult
    {
        /// <summary>Transformed string with replacements applied.</summary>

        public string Output { get; set; } = string.Empty;


        /// <summary>Number of words replaced with "Fizz".</summary>

        public int FizzCount { get; set; }
        /// <summary>Number of words replaced with "Buzz".</summary>

        public int BuzzCount { get; set; }
        /// <summary>Number of words replaced with "FizzBuzz".</summary>

        public int FizzBuzzCount { get; set; }


        /// <summary>Total number of replaced words.</summary>

        public int TotalCount =>
            FizzCount + BuzzCount + FizzBuzzCount;

    }
}
