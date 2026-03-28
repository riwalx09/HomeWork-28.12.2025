using System;

namespace DocumentRenderer
{
    public class TextDocument : Document
    {
        // Дополнительное свойство — текстовое содержимое
        public string Content { get; set; }

        // Конструктор: вызывает базовый + задаёт содержимое
        public TextDocument(string author, string content)
            : base(author)
        {
            Content = content;
        }

        // Обязательная реализация абстрактного метода
        public override void Render()
        {
            Console.WriteLine($"[Текст] Автор: {Author}");
            Console.WriteLine($"Содержимое: {Content}");
        }
    }
}