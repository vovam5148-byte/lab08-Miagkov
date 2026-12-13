
int lessonNumber = 5;

while (lessonNumber >= 1)
{
    Console.WriteLine($"Пара {lessonNumber}");
    lessonNumber--;
}

Console.WriteLine("Пары закончились");


Console.WriteLine("Вводите оценки по одной, для завершения введите -1:");

int grade = int.Parse(Console.ReadLine()!);
int count = 0;

while (grade != -1)
{
    Console.WriteLine($"Оценка принята: {grade}");
    count++;

    grade = int.Parse(Console.ReadLine()!);
}

Console.WriteLine("Ввод завершён");
Console.WriteLine($"Количество оценок: {count}");



int sum = 0;
int count1 = 0;
int maxGrade = int.MinValue;

Console.WriteLine("Вводите оценки, для завершения введите -1:");

int grade1 = int.Parse(Console.ReadLine()!);

while (grade1 != -1)
{
    sum += grade1;
    count++;

    if (grade1 > maxGrade)
    {
        maxGrade = grade1;
    }

    grade = int.Parse(Console.ReadLine()!);
}

if (count > 0)
{
    Console.WriteLine($"Сумма оценок: {sum}");
    Console.WriteLine($"Количество оценок: {count1}");
    Console.WriteLine($"Средний балл: {(double)sum / count1}");
    Console.WriteLine($"Наибольшая оценка: {maxGrade}");
}
else
{
    Console.WriteLine("Оценок не было введено");
}


string correctPassword = "qwerty123";
int attempts = 0;

while (true)
{
    Console.Write("Введите пароль от личного кабинета: ");
    string password = Console.ReadLine()!;

    if (password == correctPassword)
    {
        Console.WriteLine("Доступ разрешён");
        Console.WriteLine($"Неудачных попыток: {attempts}");
        break;
    }

    attempts++;
    Console.WriteLine("Неверный пароль, попробуйте снова");
}


string answer;
int count3 = 0;

do
{
    Console.Write("Добавить запись? (да/нет): ");
    answer = Console.ReadLine()!.ToLower();

    count++;

    Console.WriteLine("Запись добавлена");

} while (answer == "да");

Console.WriteLine($"Всего добавлено записей: {count3}");

// А

int n = 7;
int i = 1;

while (i <= 10)
{
    Console.WriteLine($"{n} x {i} = {n * i}");
    i++;
}

// Б

int count4 = 0;

Console.WriteLine("Введите имена учеников.");
Console.WriteLine("Для завершения введите «конец».");

string name = Console.ReadLine()!;

while (name.ToLower() != "конец")
{
    count++;

    name = Console.ReadLine()!;
}

Console.WriteLine($"Количество учеников: {count4}");


Console.WriteLine("Введите свою фамилию");
string surname = Console.ReadLine()!.Trim();

if (string.IsNullOrEmpty(surname)) {
    Console.WriteLine("Фамилия не введена. Завершение работы.");
    return;
}

Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
var assigned = Enumerable.Range(1, 10)
    .OrderBy(_ => rnd.Next())
    .Take(2)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");

// 3 

int up = 10;
int re = 1;

while (re <= up)
{
    Console.WriteLine($"{re} → {re * re}");
    re++;
}

// 10 

int count6 = 0;

Console.WriteLine("Введите оценки.");
Console.WriteLine("Для завершения введите -1.");

int grade6 = int.Parse(Console.ReadLine()!);

while (grade6 != -1)
{
    if (grade6 == 5)
    {
        count++;
    }

    grade6 = int.Parse(Console.ReadLine()!);
}

Console.WriteLine($"Количество отличных оценок: {count6}");






