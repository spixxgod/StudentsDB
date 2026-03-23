namespace StudentsDB.Entities
{
    /// <summary>
    /// Класс, представляющий модель данных студента и его полей.
    /// Используется для передачи данных между слоями приложения (БД, UI).
    /// Содержит свойства, соответствующие полям таблицы StudentGrades.
    /// </summary>
    public class Student
    {
        /// <summary>
        /// Уникальный идентификатор записи (первичный ключ в БД)
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Полное имя (ФИО)
        /// </summary>
        public string FullName { get; set; } = "";

        /// <summary>
        /// Название факультета
        /// </summary>
        public string Faculty { get; set; } = "";

        /// <summary>
        /// Номер семестра (от 1 до 8)
        /// </summary>
        public int Semester { get; set; }

        /// <summary>
        /// Название специальности
        /// </summary>
        public string Speciality { get; set; } = "";

        /// <summary>
        /// Название учебного предмета
        /// </summary>
        public string Subject { get; set; } = "";

        /// <summary>
        /// Оценка по предмету (от 2 до 5)
        /// </summary>
        public int Grade { get; set; }
    }
}