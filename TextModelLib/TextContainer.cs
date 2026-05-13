using System.Collections.Generic; // Потрібно для використання List
using System.Text; // Потрібно для StringBuilder (ефективна робота з великими текстами)

namespace TextModelLib
{
    public class TextContainer
    {
        // Приватний список, де ми будемо зберігати наші рядки. Це і є "Контейнер".
        private List<CustomLine> _lines;

        // Конструктор контейнера
        public TextContainer()
        {
            // Обов'язково треба створити сам список, інакше він буде порожнім (null) і програма впаде
            _lines = new List<CustomLine>();
        }

        // 1. Метод: Додавання рядка до тексту
        public void AddLine(CustomLine newLine)
        {
            _lines.Add(newLine);
        }

        // 2. Метод: Видалення рядка з тексту (будемо видаляти за номером/індексом)
        public void RemoveLineAt(int index)
        {
            // Перевіряємо, чи існує такий номер рядка, щоб уникнути помилки
            if (index >= 0 && index < _lines.Count)
            {
                _lines.RemoveAt(index);
            }
        }

        // 3. Метод: Заміна рядка
        public void ReplaceLineAt(int index, CustomLine newLine)
        {
            if (index >= 0 && index < _lines.Count)
            {
                _lines[index] = newLine;
            }
        }

        // 4. Метод: Очищення тексту
        public void Clear()
        {
            _lines.Clear();
        }

        // 5. Метод: Повернення кількості рядків
        public int GetLinesCount()
        {
            return _lines.Count;
        }

        // 6. Метод: Повернення всіх цифр з усього тексту
        public string GetAllDigitsFromText()
        {
            // StringBuilder працює швидше, ніж якщо ми будемо просто писати string + string
            StringBuilder allDigits = new StringBuilder();

            // Проходимося циклом по всіх рядках, які є в нашому списку
            foreach (CustomLine line in _lines)
            {
                // Викликаємо метод, який ми написали на Кроці 2
                allDigits.Append(line.GetDigits());
            }

            return allDigits.ToString();
        }

        // Допоміжний метод: щоб консоль могла взяти конкретний рядок і показати його на екрані
        public CustomLine GetLineAt(int index)
        {
            if (index >= 0 && index < _lines.Count)
            {
                return _lines[index];
            }
            return null; // Якщо рядка немає, повертаємо нічого
        }
    }
}