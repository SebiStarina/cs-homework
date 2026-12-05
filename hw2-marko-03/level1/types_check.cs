const int N = 3; // ваш номер у списку

// Значення та незмінність string (лекція 05)
int a = 50 + N;
int b = a;
b += 10;

string s1 = $"ST-{N:D2}";
string s2 = s1; 
s2 = s2.ToLower();

// Null-безпека (лекція 05)
string? rawInput = N % 2 == 0 ? null : $"  student_{N}  ";
string login = rawInput?.Trim() ?? "guest";

// Переповнення byte (лекції 04, 06)
byte limit = (byte)(245 + N % 11);
byte next = unchecked((byte)(limit + 15));

Console.WriteLine($"{nameof(a)}={a}, {nameof(b)}={b}");
Console.WriteLine($"{nameof(s1)}={s1}, {nameof(s2)}={s2}");
Console.WriteLine($"{nameof(login)}={login}");
Console.WriteLine($"{nameof(limit)}={limit}, {nameof(next)}={next}");
