using OOP_RATIONAL;

Rational first = new(3, 4);
Rational second = new(-2, 7);
Rational integer = new(5);
Rational simplified = new(4, -8);

Console.WriteLine(first);
Console.WriteLine(second);
Console.WriteLine(integer);
Console.WriteLine(simplified);

Console.WriteLine($"first + second = {first + second}");
Console.WriteLine($"first - second = {first - second}");
Console.WriteLine($"first * second = {first * second}");
Console.WriteLine($"first / second = {first / second}");
Console.WriteLine($"first + second * integer = {first + second * integer}");

Console.WriteLine($"first == second: {first == second}");
Console.WriteLine($"first != second: {first != second}");
Console.WriteLine($"first > second: {first > second}");
Console.WriteLine($"first < second: {first < second}");
Console.WriteLine($"first >= second: {first >= second}");
Console.WriteLine($"first <= second: {first <= second}");
