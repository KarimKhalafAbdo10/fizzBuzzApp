using System;
using Xunit;
using FizzBuzzApp;
namespace FizzBuzzApp.Tests
{ /// <summary>
  /// Tests the main scenarios of FizzBuzzDetector.
  /// </summary>
    public class FizzBuzzTests
    {
        private readonly FizzBuzzDetector _detector = new();
        /// <summary>
        /// Tests replacement of every third word.
        /// </summary>
        [Fact]
        public void GetOverlappings_ReplacesThirdWordWithFizz()
        {
            var result = _detector.GetOverlappings(
                "one two three four six seven");

            Assert.Equal(
                "one two Fizz four Buzz Fizz",
                result.Output);

            Assert.Equal(2, result.FizzCount);
        }
        /// <summary>
        /// Tests replacement of every fifth word.
        /// </summary>
        [Fact]
        public void GetOverlappings_ReplacesFifthWordWithBuzz()
        {
            var result = _detector.GetOverlappings(
                "one two three four five six");

            Assert.Equal(
                "one two Fizz four Buzz Fizz",
                result.Output);

            Assert.Equal(1, result.BuzzCount);
        }

        /// <summary>
        /// Tests replacement of every fifteenth word.
        /// </summary>
        /// 
        [Fact]
        public void GetOverlappings_ReplacesFifteenthWordWithFizzBuzz()
        {
            var result = _detector.GetOverlappings(
                "one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen");

            Assert.Contains("FizzBuzz", result.Output);
            Assert.Equal(1, result.FizzBuzzCount);
        }

        /// <summary>
        /// Tests that punctuation and spaces are preserved.
        /// </summary>

        [Fact]
        public void GetOverlappings_PreservesPunctuationAndWhitespace()
        {
            var result = _detector.GetOverlappings(
                "one, two! three? four. five!");

            Assert.Equal(
                "one, two! Fizz? four. Buzz!",
                result.Output);
        }

        /// <summary>
        /// Tests that apostrophes inside words are handled correctly.
        /// </summary>

        [Fact]
        public void GetOverlappings_HandlesApostrophes()
        {
            var result = _detector.GetOverlappings(
                "one two three four It's six");

            Assert.Equal(
                "one two Fizz four Buzz Fizz",
                result.Output);
        }

        /// <summary>
        /// Tests that null input throws an exception.
        /// </summary>

        [Fact]
        public void GetOverlappings_ReturnsCorrectTotalCount()
        {
            var result = _detector.GetOverlappings(
                "one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen");

            Assert.Equal(7, result.TotalCount);
        }


        /// <summary>
        /// Tests that all replacement counters are calculated correctly.
        /// </summary>

        [Fact]
        public void GetOverlappings_ThrowsExceptionForNullInput()
        {
            Assert.Throws<ArgumentNullException>(
                () => _detector.GetOverlappings(null!));
        }

        /// <summary>
        /// Tests the complete example provided in the challenge.
        /// </summary>

        [Fact]
        public void GetOverlappings_PreservesWordsThatAreNotReplaced()
        {
            var result = _detector.GetOverlappings(
                "apple banana orange grape mango");

            Assert.Equal(
                "apple banana Fizz grape Buzz",
                result.Output);
        }




        [Fact]
        public void GetOverlappings_MaryExample_ReturnsCorrectOutput()
        {
            var result = _detector.GetOverlappings(
                "Mary had a little lamb\nLittle lamb, little lamb\nMary had a little lamb\nIt's fleece was white as snow");

            Assert.Equal(
                "Mary had Fizz little Buzz\nFizz lamb, little Fizz\nBuzz had Fizz little lamb\nFizzBuzz fleece was Fizz as Buzz",
                result.Output);

            Assert.Equal(9, result.TotalCount);



        }


    }
}
