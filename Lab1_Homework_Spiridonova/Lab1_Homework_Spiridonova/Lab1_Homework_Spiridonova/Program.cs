//1
int num1 = int.Parse(Console.ReadLine());
int num2 = int.Parse(Console.ReadLine());
int sum = num1 + num2;
int difference = num1 - num2;
int product = num1 * num2;
double quotient = (double)num1 / num2;
Console.WriteLine($"Сумма: {sum}");
Console.WriteLine($"Разность: {difference}");
Console.WriteLine($"Произведение: {product}");
Console.WriteLine($"Частное: {quotient}");

//2
Console.Write("Введите ваше имя: ");
string name = Console.ReadLine();
Console.Write("Введите ваш возраст: ");
int age = int.Parse(Console.ReadLine());
Console.Write("Введите ваш любимый язык программирования: ");
string language = Console.ReadLine();
Console.WriteLine($"Привет, {name}!");
Console.WriteLine($"Тебе {age} лет");
Console.WriteLine($"Твой любимый язык программирования — {language}");

//3
Console.Write("Введите коэффициент a: ");
int a = int.Parse(Console.ReadLine());
Console.Write("Введите коэффициент b: ");
int b = int.Parse(Console.ReadLine());
Console.Write("Введите коэффициент c: ");
int c = int.Parse(Console.ReadLine());
int x = 5;
double result = a * (x * x) + b * x + c;
Console.WriteLine($"f(5) = {result}");

//4
Console.Write("Введите ваше имя: ");
string name = Console.ReadLine();
Console.Write("Введите ваш возраст: ");
int age = int.Parse(Console.ReadLine());
Console.Write("Введите ваш город: ");
string city = Console.ReadLine();
Console.Write("Введите ваше любимое число: ");
double favoriteNumber = double.Parse(Console.ReadLine());
Console.Write("Введите температуру в C: ");
double celsius = double.Parse(Console.ReadLine());
double fahrenheit = (celsius * 9 / 5) + 32;
Console.WriteLine("=== ПЕРСОНАЛЬНЫЙ ПРОФИЛЬ ===");
Console.WriteLine($"Привет, {name}!");
Console.WriteLine($"Тебе {age} лет");
Console.WriteLine($"в следующем году тебе будет {age + 1}");

Console.WriteLine($"Ты живешь в городе {city}");
Console.WriteLine($"Твое люмиое число: {favoriteNumber} (в квадрате:{favoriteNumber * favoriteNumber})");

Console.WriteLine($"Температура за окном:");
Console.WriteLine($"- В Цельсиях: {celsius}C ");
Console.WriteLine($"- В Фаренгейтах: {fahrenheit}F");

Console.WriteLine("=== КОНЕЦ ПРОФИЛЯ ===");