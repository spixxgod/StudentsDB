using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using StudentsDB.Entities;

namespace StudentsDB.DB
{
    /// <summary>
    /// Класс для взаимодействия с SQLite базой данных.
    /// Выполняет операции создания БД, добавления, загрузки, обновления, удаления записей.
    /// Также ведёт лог операций и ошибок.
    /// </summary>
    public class Database
    {
        public string DbFile { get; private set; } // Путь к файлу базы
        private string connectionString;           // Строка подключения к БД
        private string logFilePath;                // Путь к файлу лога

        /// <summary>
        /// Конструктор класса Database.
        /// Инициализирует путь к файлу БД, строку подключения и путь к файлу лога.
        /// </summary>
        /// <param name="dbFile">Путь к файлу базы данных SQLite</param>
        public Database(string dbFile)
        {
            DbFile = dbFile;
            connectionString = $"Data Source={DbFile};Version=3;";
            logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database_log.txt");
        }

        /// <summary>
        /// Записывает информацию об ошибке в файл лога.
        /// </summary>
        /// <param name="methodName">Название метода, в котором произошла ошибка</param>
        /// <param name="error">Текст ошибки</param>
        private void LogError(string methodName, string error)
        {
            try
            {
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {methodName} | Ошибка: {error}{Environment.NewLine}";
                File.AppendAllText(logFilePath, logEntry);
            }
            catch
            {
                // Игнорируем ошибки логирования, чтобы не нарушать работу приложения
            }
        }

        /// <summary>
        /// Записывает информацию об успешной операции в файл лога.
        /// </summary>
        /// <param name="methodName">Название выполненного метода</param>
        /// <param name="details">Детали операции</param>
        private void LogOperation(string methodName, string details)
        {
            try
            {
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {methodName} | {details}{Environment.NewLine}";
                File.AppendAllText(logFilePath, logEntry);
            }
            catch
            {
                // Игнорируем ошибки логирования
            }
        }

        /// <summary>
        /// Создает таблицу StudentGrades в базе данных, если она еще не существует.
        /// Таблица содержит поля: Id, FullName, Faculty, Semester, Speciality, Subject, Grade.
        /// </summary>
        public void CreateDatabase()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"CREATE TABLE IF NOT EXISTS StudentGrades (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    FullName TEXT NOT NULL,
                                    Faculty TEXT NOT NULL,
                                    Semester INTEGER NOT NULL,
                                    Speciality TEXT NOT NULL,
                                    Subject TEXT NOT NULL,
                                    Grade INTEGER NOT NULL
                                   )";
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
                LogOperation("CreateDatabase", "База данных создана или уже существует");
            }
            catch (Exception ex)
            {
                LogError("CreateDatabase", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Добавляет новую запись об успеваемости студента в базу данных.
        /// Перед добавлением выполняет валидацию данных студента.
        /// </summary>
        /// <param name="grade">Объект Student с данными для добавления</param>
        public void AddGrade(Student grade)
        {
            try
            {
                ValidateStudent(grade);

                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"INSERT INTO StudentGrades (FullName, Faculty, Semester, Speciality, Subject, Grade)
                                   VALUES (@FullName, @Faculty, @Semester, @Speciality, @Subject, @Grade)";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", grade.FullName);
                        command.Parameters.AddWithValue("@Faculty", grade.Faculty);
                        command.Parameters.AddWithValue("@Semester", grade.Semester);
                        command.Parameters.AddWithValue("@Speciality", grade.Speciality);
                        command.Parameters.AddWithValue("@Subject", grade.Subject);
                        command.Parameters.AddWithValue("@Grade", grade.Grade);

                        command.ExecuteNonQuery();
                    }
                }
                LogOperation("AddGrade", $"Добавлена запись: {grade.FullName} - {grade.Subject} ({grade.Grade})");
            }
            catch (Exception ex)
            {
                LogError("AddGrade", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Загружает все записи из таблицы StudentGrades.
        /// Возвращает список объектов Student, отсортированный по ФИО.
        /// </summary>
        /// <returns>Список всех записей об успеваемости студентов</returns>
        public List<Student> LoadGrades()
        {
            var grades = new List<Student>();
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM StudentGrades ORDER BY FullName";

                    using (var command = new SQLiteCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            grades.Add(new Student
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                FullName = reader["FullName"]?.ToString() ?? "",
                                Faculty = reader["Faculty"]?.ToString() ?? "",
                                Semester = Convert.ToInt32(reader["Semester"]),
                                Speciality = reader["Speciality"]?.ToString() ?? "",
                                Subject = reader["Subject"]?.ToString() ?? "",
                                Grade = Convert.ToInt32(reader["Grade"])
                            });
                        }
                    }
                }
                LogOperation("LoadGrades", $"Загружено {grades.Count} записей");
                return grades;
            }
            catch (Exception ex)
            {
                LogError("LoadGrades", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Обновляет существующую запись в базе данных.
        /// Выполняет валидацию данных перед обновлением.
        /// </summary>
        /// <param name="grade">Объект Student с обновленными данными</param>
        public void UpdateGrade(Student grade)
        {
            try
            {
                if (grade == null)
                    throw new ArgumentNullException(nameof(grade), "Запись не может быть null");

                ValidateStudent(grade);

                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"UPDATE StudentGrades SET 
                                    FullName = @FullName,
                                    Faculty = @Faculty,
                                    Semester = @Semester,
                                    Speciality = @Speciality,
                                    Subject = @Subject,
                                    Grade = @Grade
                                   WHERE Id = @Id";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", grade.FullName);
                        command.Parameters.AddWithValue("@Faculty", grade.Faculty);
                        command.Parameters.AddWithValue("@Semester", grade.Semester);
                        command.Parameters.AddWithValue("@Speciality", grade.Speciality);
                        command.Parameters.AddWithValue("@Subject", grade.Subject);
                        command.Parameters.AddWithValue("@Grade", grade.Grade);
                        command.Parameters.AddWithValue("@Id", grade.Id);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                            throw new Exception($"Запись с ID {grade.Id} не найдена");
                    }
                }
                LogOperation("UpdateGrade", $"Обновлена запись ID {grade.Id}: {grade.FullName} - {grade.Subject}");
            }
            catch (Exception ex)
            {
                LogError("UpdateGrade", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Удаляет запись из базы данных по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор записи для удаления</param>
        public void DeleteGrade(int id)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM StudentGrades WHERE Id = @Id";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                            throw new Exception($"Запись с ID {id} не найдена");
                    }
                }
                LogOperation("DeleteGrade", $"Удалена запись ID {id}");
            }
            catch (Exception ex)
            {
                LogError("DeleteGrade", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Выполняет валидацию данных студента перед добавлением или обновлением.
        /// Проверяет не null, заполненность полей, допустимые значения семестра и оценки.
        /// </summary>
        /// <param name="student">Объект Student для проверки</param>
        private void ValidateStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student), "Студент не может быть null");

            if (string.IsNullOrWhiteSpace(student.FullName))
                throw new ArgumentException("ФИО не может быть пустым");

            if (string.IsNullOrWhiteSpace(student.Faculty))
                throw new ArgumentException("Факультет не может быть пустым");

            if (student.Semester < 1 || student.Semester > 8)
                throw new ArgumentException("Семестр должен быть от 1 до 8");

            if (string.IsNullOrWhiteSpace(student.Speciality))
                throw new ArgumentException("Специальность не может быть пустой");

            if (string.IsNullOrWhiteSpace(student.Subject))
                throw new ArgumentException("Предмет не может быть пустым");

            if (student.Grade < 2 || student.Grade > 5)
                throw new ArgumentException("Оценка должна быть от 2 до 5");
        }
    }
}