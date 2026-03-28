using System;

namespace DocumentRenderer
{
    public class ImageDocument : Document
    {
        // Дополнительное свойство — разрешение изображения
        public string Resolution { get; set; }

        // Конструктор: вызывает базовый + задаёт разрешение
        public ImageDocument(string author, string resolution)
            : base(author)
        {
            Resolution = resolution;
        }

        // Обязательная реализация абстрактного метода
        public override void Render()
        {
            Console.WriteLine($"[Изображение] Автор: {Author}");
            Console.WriteLine($"Рендеринг изображения с разрешением {Resolution}");
        }
    }
}