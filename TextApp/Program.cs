using System;
using TextModelLib; // Підключаємо нашу бібліотеку!

namespace TextApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Лабораторна робота: Робота з текстом ---");

            // 1. Створюємо наш контейнер
            TextContainer myText = new TextContainer();

            // 2. Створюємо окремі рядки і відразу додаємо їх у контейнер
            myText.AddLine(new CustomLine("Привіт! Це мій перший рядок."));
            myText.AddLine(new CustomLine("Сьогодні 15 травня 2026 року.")); // Тут є цифри
            myText.AddLine(new CustomLine("Я купив 3 яблука та 5 груш.")); // І тут є цифри

            // Перевіряємо кількість
            Console.WriteLine($"\nКількість рядків у тексті: {myText.GetLinesCount()}");

            // 3. Знайдемо всі цифри
            Console.WriteLine($"Всі цифри, знайдені в тексті: {myText.GetAllDigitsFromText()}");

            // 4. Демонстрація заміни рядка (індекси починаються з 0, тому 0 - це перший рядок)
            Console.WriteLine("\nЗамінюємо перший рядок...");
            myText.ReplaceLineAt(0, new CustomLine("Оновлений перший рядок без цифр."));

            // 5. Демонстрація видалення рядка (видалимо другий рядок - індекс 1)
            Console.WriteLine("Видаляємо другий рядок...");
            myText.RemoveLineAt(1);

            // Виведемо те, що залишилось
            Console.WriteLine($"\nНова кількість рядків: {myText.GetLinesCount()}");
            for (int i = 0; i < myText.GetLinesCount(); i++)
            {
                // Беремо рядок з контейнера і читаємо його властивість Text
                Console.WriteLine($"- Рядок {i}: {myText.GetLineAt(i).Text}");
            }

            // 6. Очищення
            Console.WriteLine("\nОчищаємо текст повністю...");
            myText.Clear();
            Console.WriteLine($"Кількість рядків після очищення: {myText.GetLinesCount()}");

            Console.ReadLine(); // Щоб консоль не закрилась миттєво
        }
    }
}