namespace DocumentRenderer
{
    // Абстрактный класс — нельзя создать экземпляр напрямую
    // Служит шаблоном для всех типов документов
    public abstract class Document
    {
        // Общее свойство для всех документов — автор
        public string Author { get; set; }

        // Конструктор базового класса
        protected Document(string author)
        {
            Author = author;
        }

        // Абстрактный метод — НЕТ реализации
        // Каждый наследник ОБЯЗАН его реализовать
        public abstract void Render();
    }
}