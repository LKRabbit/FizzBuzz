using FizzBuzz.Console.Services;

namespace FizzBuzz.Tests
{
    public class FizzBuzzServiceTests
    {
        private readonly FizzBuzzService _service = new();

        [Theory]
        [InlineData(3, "Fizz")]
        [InlineData(5, "Buzz")]
        [InlineData(15, "FizzBuzz")]
        [InlineData(45, "FizzBuzz")]
        [InlineData(1, "1")]
        [InlineData(7, "7")]
        public void GetValue_ReturnsExpectedResult(int input, string expected)
        {
            var result = _service.GetValue(input);

            Assert.Equal(expected, result);
        }
    }
}
