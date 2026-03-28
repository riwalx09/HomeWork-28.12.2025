using System;
using System.Collections.Generic;

namespace DocumentRenderer
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Рендеринг документов ---\n");
            Console.WriteLine("Начинаю рендеринг...");

            // Список базового типа Document
            // Внутри лежат объекты разных типов — полиморфизм!
            List<Document> documents = new List<Document>
            {
                new TextDocument(
                    "Лев Толстой",
                    "Все счастливые семьи похожи друг на друга..."
                ),
                new ImageDocument(
                    "Иван Шишкин",
                    "3558x2180"
                ),
                new TextDocument(
                    "Михаил Булгаков",
                    "В белом плаще с кровавым подбоем..."
                )
            };

            // Единый цикл для всех типов документов
            // Каждый объект вызывает СВОЮ версию Render()
            foreach (Document document in documents)
            {
                Console.WriteLine("--------------------");
                document.Render();  // Полиморфный вызов
            }
        }
    }
}