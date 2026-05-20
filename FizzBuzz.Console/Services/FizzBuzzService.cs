namespace FizzBuzz.Console.Services
{
    public class FizzBuzzService
    {
        public string GetValue(int number)
        {
            if (number % 15 == 0)  // For numbers that are multiples of both three and five, print “FizzBuzz"
                return "FizzBuzz";

            if (number % 3 == 0) // For multiples of three, print “Fizz” instead of the number.
                return "Fizz";

            if (number % 5 == 0) // For multiples of five, print “Buzz” instead of the number.
                return "Buzz";

            return number.ToString(); // As its not multiple(s) of three and/or five printing number.
        }
    }
}
