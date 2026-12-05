using System.Globalization;
var culture = new CultureInfo("uk-UA");
CultureInfo.CurrentCulture = culture;
CultureInfo.CurrentUICulture = culture;
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

const int N = 3;
Console.Write("Введите число любое: ");
string? input = Console.ReadLine();
decimal number = 0;

while(true)
{
    if(decimal.TryParse(input, out number))
    {
        if(number < 0)
        {
            Console.Error.Write("Число не может быть меньше ноля. Попробуйте ещё раз: ");
            input = Console.ReadLine();
            continue;
        }
        break;
    }
    else
    {
        Console.Error.Write("Инпут не может быть буквами. Попробуйте ещё раз(впишите числа): ");
        input = Console.ReadLine();
    }
}

DateOnly date = new DateOnly(2026, 9, 1).AddDays(N);
decimal discount = 0.05m + (N % 5) * 0.01m;
decimal finalPrice = number * (1m - discount);
string line = new string('-', 38);

Console.WriteLine(line);
Console.Write("|Дата(dd.MM.yyyy): "); Console.WriteLine($"      {date}  |");
Console.Write("|Скидка:"); Console.WriteLine($"                    {discount}     |");
Console.Write("|Цена(С округлением): "); Console.WriteLine($"     {Math.Round(finalPrice, 2)}     |");
Console.Write("|Цена(Округление ноля):"); Console.WriteLine($"    {Math.Round(finalPrice, 2, MidpointRounding.AwayFromZero)}     |");
Console.WriteLine(line);
Console.WriteLine($"Поточная культура: {CultureInfo.CurrentCulture.Name}");