using FizzBuzz.Console.Services;

var fizzBuzzService = new FizzBuzzService();

for (int i = 1; i <= 100; i++)
{
    Console.WriteLine(fizzBuzzService.GetValue(i));
}