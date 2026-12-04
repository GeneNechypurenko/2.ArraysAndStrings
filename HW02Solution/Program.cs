/*
    ======================================================================================================================================
                                    ДОМАШНЄ ЗАВДАННЯ 02 тема: null-оператори, масиви, рядки, StringBuilder
    ======================================================================================================================================
*/

using System.Text;                                    // для StringBuilder (рівень 3)

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// ===================================== РІВЕНЬ 1 =====================================

Console.Write("Скільки трофеїв здобув загін? ");
int count = int.Parse(Console.ReadLine() ?? "0");
int[] trophies = new int[count];                      // усі елементи = 0

for (int i = 0; i < trophies.Length; i++)
{
    Console.Write($"Цінність трофея {i + 1}: ");
    trophies[i] = int.Parse(Console.ReadLine() ?? "0");     // запис у масив — потрібен індекс, тому for
}

int total = 0;
int best = trophies[0];
foreach (int value in trophies)                       // лише читання — індекс не потрібен
{
    total += value;
    if (value > best)
    {
        best = value;
    }
}
Console.WriteLine($"Загальна цінність: {total}, найцінніший трофей: {best}");

//  1. Чому після Array.Sort(sorted) масив trophies залишився в початковому порядку?
int[] sorted = (int[])trophies.Clone();               // новий масив з копією значень
Array.Sort(sorted);
Array.Reverse(sorted);
Console.WriteLine($"Трофеї за спаданням: {string.Join(", ", sorted)}");
Console.WriteLine($"Найцінніший: {sorted[0]}, найдешевший: {sorted[^1]}");
Console.WriteLine($"Перший трофей в оригінальному порядку: {trophies[0]}");

Console.WriteLine();

//  2. Чому всі слоти new string?[5] — null? Що обчислюють backpack[i] ?? "(порожньо)" і backpack[i]?.Length ?? 0?
string?[] backpack = new string?[5];
for (int i = 0; i < backpack.Length; i++)
{
    Console.Write($"Предмет для слоту {i + 1} (Enter — залишити порожнім): ");
    string input = Console.ReadLine() ?? "";
    if (!string.IsNullOrWhiteSpace(input))
    {
        backpack[i] = input.Trim();
    }
}

int longest = 0;
for (int i = 0; i < backpack.Length; i++)
{
    Console.WriteLine($"Слот {i + 1}: {backpack[i] ?? "(порожньо)"}");
    int length = backpack[i]?.Length ?? 0;            // порожній слот: ?. дає null, ?? перетворює його на 0
    if (length > longest)
    {
        longest = length;
    }
}
Console.WriteLine($"Найдовша назва: {longest} символів");

// ===================================== РІВЕНЬ 2 =====================================

Console.WriteLine();

// ----- Реєстрація загону -----
Console.Write("Учасники загону через кому: ");
string[] names = (Console.ReadLine() ?? "").Split(',');     // "  брок, АРІЕЛЬ ,, торін" → 4 частини, третя порожня

for (int i = 0; i < names.Length; i++)
{
    names[i] = names[i].Trim();                       // Trim повертає НОВИЙ рядок — його треба зберегти
    if (string.IsNullOrWhiteSpace(names[i]))
    {
        names[i] = "Безіменний";
    }
    else
    {
        names[i] = char.ToUpper(names[i][0]) + names[i][1..].ToLower();     // новий рядок з першої літери і решти
    }
}
Console.WriteLine($"Загін: {string.Join(", ", names)}");

Console.Write("Кого шукаємо в загоні? ");
string searchName = (Console.ReadLine() ?? "").Trim();
int foundIndex = -1;
for (int i = 0; i < names.Length; i++)
{
    //  4. Чому для пошуку використали string.Equals з OrdinalIgnoreCase, а не names[i] == searchName?
    if (string.Equals(names[i], searchName, StringComparison.OrdinalIgnoreCase))
    {
        foundIndex = i;
        break;
    }
}
if (foundIndex == -1)
{
    Console.WriteLine("Такого учасника немає");
}
else
{
    Console.WriteLine($"{names[foundIndex]} у загоні, позиція {foundIndex + 1}");
}

// ----- Бойовий сувій -----
Console.Write("Сувій (заклинання -> ціль): ");
string scroll = Console.ReadLine() ?? "";

//  5. Навіщо перевіряти arrow == -1 перед вирізанням частин сувою?
int arrow = scroll.IndexOf("->");
if (arrow == -1)
{
    Console.WriteLine("Сувій пошкоджено: немає цілі");
}
else
{
    string spell = scroll[..arrow].Trim().ToLower();  // усе до стрілки
    string target = scroll[(arrow + 2)..].Trim();     // усе після стрілки: сама стрілка — 2 символи

    if (string.IsNullOrWhiteSpace(spell) || string.IsNullOrWhiteSpace(target))
    {
        Console.WriteLine("Сувій пошкоджено: порожня частина");
    }
    else
    {
        Console.WriteLine($"Заклинання «{spell}» летить у ціль: {target.ToUpper()}");
        if (spell.Contains("вогн"))
        {
            Console.WriteLine("Вогняне заклинання! Шкода x2");
        }
        else if (spell.StartsWith("крижан"))
        {
            Console.WriteLine("Ціль заморожено на 1 хід");
        }
        else
        {
            Console.WriteLine("Звичайне заклинання");
        }
    }
}

// ===================================== РІВЕНЬ 3 =====================================

Console.WriteLine();

int[] gold = new int[names.Length];
for (int i = 0; i < names.Length; i++)
{
    Console.Write($"Скільки золота здобув {names[i]}? ");
    gold[i] = int.Parse(Console.ReadLine() ?? "0");
}

//  6. Навіщо StringBuilder, якщо літопис можна скласти через +=?
StringBuilder chronicle = new StringBuilder();
int totalGold = 0;
int bestIndex = 0;
for (int i = 0; i < names.Length; i++)
{
    chronicle.AppendLine($"{names[i].PadRight(12)}| {gold[i]} золота");
    totalGold += gold[i];
    if (gold[i] > gold[bestIndex])
    {
        bestIndex = i;
    }
}
chronicle.AppendLine(new string('=', 30));
chronicle.Append($"Герой походу: {names[bestIndex].ToUpper()}");

//  6. Чому заголовок довелося додавати через Insert(0, ...)?
chronicle.Insert(0, $"===== Літопис походу (учасників: {names.Length}, золота: {totalGold}) ====={Environment.NewLine}");

Console.WriteLine(chronicle.ToString());

/*
    1. Чому після Array.Sort(sorted) масив trophies залишився в початковому порядку? Що змінилося б, якби копію зробили так:
       int[] sorted = trophies;?
    2. Чому всі елементи new int[count] дорівнюють 0, а всі слоти new string?[5] — null? Що саме обчислюють вирази
       backpack[i] ?? "(порожньо)" і backpack[i]?.Length ?? 0 для порожнього слоту? Що буде, якщо в другому виразі прибрати ?.
    3. (Рівень 2) Чому пишемо names[i] = names[i].Trim(), а не просто names[i].Trim()? І чому велику першу літеру не можна поставити
       присвоєнням names[i][0] = 'Б'?
    4. (Рівень 2) Оператор == для рядків порівнює вміст, а для масивів — посилання. Чому ж для пошуку учасника використали
       string.Equals з OrdinalIgnoreCase, а не names[i] == searchName?
    5. (Рівень 2) Навіщо перевіряти arrow == -1 перед вирізанням частин сувою? Що станеться, якщо в сувої немає стрілки, а перевірку
       прибрати?
    6. (Рівень 3) Навіщо StringBuilder, якщо літопис можна скласти через +=? Чому заголовок довелося додавати через Insert(0, ...),
       а не першим рядком через AppendLine?

    ВІДПОВІДІ НА ЧАСТИНУ «ПОЯСНИ» (еталон для розбору)

    1. 

    2. 

    3. 

    4. 

    5. 

    6. 

*/
