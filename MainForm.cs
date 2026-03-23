using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using StudentsDB.DB;
using StudentsDB.Entities;
using StudentsDB.Utils;
#nullable disable

namespace StudentsDB.UI
{
    /// <summary>
    /// Главное окно приложения.
    /// Содержит DataGridView для отображения записей, панель поиска и фильтрации,
    /// а также функции для управления БД.
    /// </summary>
    public partial class MainForm : Form
    {
        private Database db;           // Объект для работы с базой данных
        private string currentDbFile;  // Имя текущего файла базы данных

        /// <summary>
        /// Конструктор главной формы.
        /// Инициализирует компоненты, создает базу данных по умолчанию,
        /// загружает данные и настраивает интерфейс.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            // При запуске используем базу по умолчанию
            currentDbFile = "students.db";

            db = new Database(currentDbFile);
            db.CreateDatabase();       // Создаем таблицу, если её нет
            RefreshTable();            // Загружаем данные в таблицу
            RefreshBackupList();       // Обновляем список бэкапов
            EnableSortingForAllColumns(); // Включаем сортировку для всех колонок
        }

        /// <summary>
        /// Включает автоматическую сортировку для всех колонок DataGridView.
        /// Позволяет пользователю сортировать данные щелчком по заголовку колонки.
        /// </summary>
        private void EnableSortingForAllColumns()
        {
            foreach (DataGridViewColumn column in dataGridViewGrades.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }

        /// <summary>
        /// Обновляет отображение данных в главной таблице.
        /// Загружает актуальные данные из БД и устанавливает заголовки колонок.
        /// Также обновляет заголовок окна с именем текущей базы.
        /// </summary>
        public void RefreshTable()
        {
            dataGridViewGrades.DataSource = null;
            dataGridViewGrades.DataSource = db.LoadGrades();

            // Показываем имя текущей базы в заголовке
            this.Text = $"Успеваемость студентов - {Path.GetFileName(currentDbFile)}";

            SetColumnHeaders();
        }

        /// <summary>
        /// Устанавливает русскоязычные заголовки для колонок таблицы.
        /// Проверяет существование каждой колонки перед установкой заголовка.
        /// </summary>
        private void SetColumnHeaders()
        {
            if (dataGridViewGrades.Columns["Id"] != null)
                dataGridViewGrades.Columns["Id"].HeaderText = "ID";
            if (dataGridViewGrades.Columns["FullName"] != null)
                dataGridViewGrades.Columns["FullName"].HeaderText = "ФИО студента";
            if (dataGridViewGrades.Columns["Faculty"] != null)
                dataGridViewGrades.Columns["Faculty"].HeaderText = "Факультет";
            if (dataGridViewGrades.Columns["Semester"] != null)
                dataGridViewGrades.Columns["Semester"].HeaderText = "Семестр";
            if (dataGridViewGrades.Columns["Speciality"] != null)
                dataGridViewGrades.Columns["Speciality"].HeaderText = "Специальность";
            if (dataGridViewGrades.Columns["Subject"] != null)
                dataGridViewGrades.Columns["Subject"].HeaderText = "Предмет";
            if (dataGridViewGrades.Columns["Grade"] != null)
                dataGridViewGrades.Columns["Grade"].HeaderText = "Оценка";
        }

        /// <summary>
        /// Обновляет список доступных бэкапов в DataGridView.
        /// Сканирует папку Backup и отображает все файлы .db.
        /// </summary>
        public void RefreshBackupList()
        {
            Directory.CreateDirectory("Backup");
            string[] backups = Directory.GetFiles("Backup", "*.db");

            var backupList = new List<object>();
            foreach (var file in backups)
            {
                backupList.Add(new { Name = Path.GetFileName(file), FullPath = file });
            }

            dataGridViewBackups.DataSource = backupList;

            if (dataGridViewBackups.Columns["FullPath"] != null)
                dataGridViewBackups.Columns["FullPath"].Visible = false;

            if (dataGridViewBackups.Columns["Name"] != null)
            {
                dataGridViewBackups.Columns["Name"].HeaderText = "Имя бэкапа";
                dataGridViewBackups.Columns["Name"].Width = 230;
            }
        }

        /// <summary>
        /// Обработчик кнопки поиска.
        /// Фильтрует записи по ФИО студента (регистронезависимый поиск).
        /// Если поле поиска пустое, просто обновляет таблицу.
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                RefreshTable();
                return;
            }

            var allGrades = db.LoadGrades();
            var filtered = allGrades
                .Where(g => g.FullName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            dataGridViewGrades.DataSource = null;
            dataGridViewGrades.DataSource = filtered;

            if (filtered.Count == 0)
            {
                MessageBox.Show($"Записей с ФИО '{searchText}' не найдено");
            }
        }

        /// <summary>
        /// Обработчик кнопки очистки поиска.
        /// Очищает поле поиска и восстанавливает полный список записей.
        /// </summary>
        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            RefreshTable();
        }

        /// <summary>
        /// Обработчик изменения выбранного поля фильтрации.
        /// Заполняет выпадающий список значений в зависимости от выбранного поля.
        /// Для семестра и оценки используются предопределенные значения,
        /// для остальных полей - уникальные значения из БД.
        /// </summary>
        private void cmbFilterField_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbFilterValue.Items.Clear();
            cmbFilterValue.Text = "";

            var allGrades = db.LoadGrades();

            switch (cmbFilterField.SelectedItem.ToString())
            {
                case "Семестр":
                    cmbFilterValue.Items.AddRange(new object[] { 1, 2, 3, 4, 5, 6, 7, 8 });
                    cmbFilterValue.DropDownStyle = ComboBoxStyle.DropDownList;
                    break;

                case "Оценка":
                    cmbFilterValue.Items.AddRange(new object[] { 2, 3, 4, 5 });
                    cmbFilterValue.DropDownStyle = ComboBoxStyle.DropDownList;
                    break;

                case "Факультет":
                    var faculties = allGrades.Select(s => s.Faculty)
                                            .Where(f => !string.IsNullOrEmpty(f))
                                            .Distinct()
                                            .OrderBy(f => f)
                                            .ToList();
                    cmbFilterValue.Items.AddRange(faculties.ToArray());
                    cmbFilterValue.DropDownStyle = ComboBoxStyle.DropDownList;
                    break;

                case "Специальность":
                    var specialities = allGrades.Select(s => s.Speciality)
                                               .Where(s => !string.IsNullOrEmpty(s))
                                               .Distinct()
                                               .OrderBy(s => s)
                                               .ToList();
                    cmbFilterValue.Items.AddRange(specialities.ToArray());
                    cmbFilterValue.DropDownStyle = ComboBoxStyle.DropDownList;
                    break;

                case "Предмет":
                    var subjects = allGrades.Select(s => s.Subject)
                                           .Where(s => !string.IsNullOrEmpty(s))
                                           .Distinct()
                                           .OrderBy(s => s)
                                           .ToList();
                    cmbFilterValue.Items.AddRange(subjects.ToArray());
                    cmbFilterValue.DropDownStyle = ComboBoxStyle.DropDownList;
                    break;
            }
        }

        /// <summary>
        /// Обработчик кнопки применения фильтра.
        /// Фильтрует записи по выбранному полю и значению.
        /// Показывает сообщение, если нет записей, соответствующих фильтру.
        /// </summary>
        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            string field = cmbFilterField.SelectedItem?.ToString();

            if (cmbFilterValue.SelectedItem == null)
            {
                MessageBox.Show("Выберите значение для фильтрации");
                return;
            }

            string value = cmbFilterValue.SelectedItem.ToString();

            var allGrades = db.LoadGrades();
            List<Student> filtered = new List<Student>();

            switch (field)
            {
                case "Факультет":
                    filtered = allGrades.Where(s =>
                        s.Faculty.Equals(value, StringComparison.OrdinalIgnoreCase)).ToList();
                    break;

                case "Семестр":
                    if (int.TryParse(value, out int semester))
                        filtered = allGrades.Where(s => s.Semester == semester).ToList();
                    break;

                case "Специальность":
                    filtered = allGrades.Where(s =>
                        s.Speciality.Equals(value, StringComparison.OrdinalIgnoreCase)).ToList();
                    break;

                case "Предмет":
                    filtered = allGrades.Where(s =>
                        s.Subject.Equals(value, StringComparison.OrdinalIgnoreCase)).ToList();
                    break;

                case "Оценка":
                    if (int.TryParse(value, out int grade))
                        filtered = allGrades.Where(s => s.Grade == grade).ToList();
                    break;
            }

            dataGridViewGrades.DataSource = null;
            dataGridViewGrades.DataSource = filtered;

            if (filtered.Count == 0)
            {
                MessageBox.Show("Нет записей, соответствующих фильтру");
            }
        }

        /// <summary>
        /// Обработчик кнопки очистки фильтра.
        /// Сбрасывает выбранные поля фильтрации и восстанавливает полный список записей.
        /// </summary>
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            cmbFilterField.SelectedIndex = 0;
            cmbFilterValue.Items.Clear();
            cmbFilterValue.Text = "";
            RefreshTable();
        }

        /// <summary>
        /// Обработчик кнопки добавления новой записи.
        /// Открывает форму AddEditStudentForm в режиме добавления.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddEditStudentForm form = new AddEditStudentForm(db, this);
            form.ShowDialog();
        }

        /// <summary>
        /// Обработчик кнопки редактирования записи.
        /// Открывает форму AddEditStudentForm в режиме редактирования с данными выбранного студента.
        /// Если запись не выбрана, показывает сообщение об ошибке.
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewGrades.CurrentRow?.DataBoundItem is Student student)
            {
                AddEditStudentForm form = new AddEditStudentForm(db, this, student);
                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите запись для редактирования");
            }
        }

        /// <summary>
        /// Обработчик кнопки удаления записи.
        /// Запрашивает подтверждение у пользователя, затем удаляет выбранную запись из БД.
        /// Если запись не выбрана, показывает сообщение об ошибке.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewGrades.CurrentRow?.DataBoundItem is Student student)
            {
                var result = MessageBox.Show(
                    $"Удалить запись?\n{student.FullName} - {student.Subject} (оценка: {student.Grade})",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    db.DeleteGrade(student.Id);
                    RefreshTable();
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для удаления");
            }
        }

        /// <summary>
        /// Обработчик кнопки создания отчета.
        /// Генерирует PDF-отчет со всеми записями и сохраняет его в выбранное пользователем место.
        /// </summary>
        private void btnReport_Click(object sender, EventArgs e)
        {
            try
            {
                var grades = db.LoadGrades();
                if (grades.Count == 0)
                {
                    MessageBox.Show("Нет данных для отчета");
                    return;
                }

                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "PDF файл (*.pdf)|*.pdf";
                    saveDialog.Title = "Сохранить отчет";
                    saveDialog.FileName = $"Успеваемость_{DateTime.Now:yyyy-MM-dd}.pdf";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        PdfReportManager.GenerateReport(grades, saveDialog.FileName);
                        MessageBox.Show($"Отчет успешно сохранен:\n{saveDialog.FileName}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании отчета: {ex.Message}");
            }
        }

        /// <summary>
        /// Обработчик кнопки создания новой базы данных.
        /// Запрашивает имя новой БД, создает файл и переключается на него.
        /// Если файл уже существует, запрашивает подтверждение перезаписи.
        /// </summary>
        private void btnCreateDb_Click(object sender, EventArgs e)
        {
            string dbName = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите имя новой базы данных (без расширения):",
                "Создание новой БД",
                "моя_база");

            if (string.IsNullOrWhiteSpace(dbName))
                return;

            string newDbFile = dbName.Trim() + ".db";

            if (File.Exists(newDbFile))
            {
                var result = MessageBox.Show(
                    $"Файл {newDbFile} уже существует.\nПерезаписать его?",
                    "Предупреждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;
            }

            try
            {
                db = null;
                GC.Collect();
                GC.WaitForPendingFinalizers();

                db = new Database(newDbFile);
                db.CreateDatabase();

                currentDbFile = newDbFile;

                RefreshTable();
                RefreshBackupList();

                MessageBox.Show($"Создана новая база данных: {newDbFile}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании БД: {ex.Message}");
                if (db == null && File.Exists(currentDbFile))
                    db = new Database(currentDbFile);
            }
        }

        /// <summary>
        /// Обработчик кнопки открытия бэкапа.
        /// Копирует выбранный файл бэкапа в рабочую директорию и открывает его.
        /// </summary>
        private void btnOpenBackup_Click(object sender, EventArgs e)
        {
            if (dataGridViewBackups.CurrentRow == null)
            {
                MessageBox.Show("Выберите бэкап для открытия.");
                return;
            }

            string backupFile = dataGridViewBackups.CurrentRow.Cells["FullPath"].Value?.ToString();

            if (string.IsNullOrEmpty(backupFile) || !File.Exists(backupFile))
            {
                MessageBox.Show("Файл бэкапа не найден.");
                return;
            }

            try
            {
                db = null;
                GC.Collect();
                GC.WaitForPendingFinalizers();

                currentDbFile = Path.GetFileName(backupFile);

                if (!File.Exists(currentDbFile))
                {
                    File.Copy(backupFile, currentDbFile, true);
                }

                db = new Database(currentDbFile);

                RefreshTable();
                RefreshBackupList();

                MessageBox.Show($"Открыта база данных: {currentDbFile}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии бэкапа: {ex.Message}");
                if (db == null && File.Exists(currentDbFile))
                    db = new Database(currentDbFile);
            }
        }

        /// <summary>
        /// Обработчик кнопки экспорта базы данных.
        /// Сохраняет текущий файл БД в выбранное пользователем место.
        /// </summary>
        private void btnExportDb_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "SQLite Database (*.db)|*.db";
                saveDialog.Title = "Экспорт базы данных";
                saveDialog.FileName = Path.GetFileName(currentDbFile);

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        db = null;
                        GC.Collect();
                        GC.WaitForPendingFinalizers();

                        File.Copy(currentDbFile, saveDialog.FileName, true);
                        db = new Database(currentDbFile);

                        MessageBox.Show($"База данных успешно экспортирована в:\n{saveDialog.FileName}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте: {ex.Message}");
                        if (db == null) db = new Database(currentDbFile);
                    }
                }
            }
        }

        /// <summary>
        /// Обработчик кнопки импорта базы данных.
        /// Загружает выбранный пользователем файл БД и переключается на него.
        /// </summary>
        private void btnImportDb_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "SQLite Database (*.db)|*.db";
                openDialog.Title = "Выберите файл базы данных для импорта";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceFile = openDialog.FileName;
                    string destFile = Path.GetFileName(sourceFile);

                    var result = MessageBox.Show(
                        $"Импортировать файл:\n{Path.GetFileName(sourceFile)}\n\n" +
                        $"Текущая база {currentDbFile} будет закрыта.",
                        "Подтверждение импорта",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result != DialogResult.Yes)
                        return;

                    try
                    {
                        db = null;
                        GC.Collect();
                        GC.WaitForPendingFinalizers();

                        File.Copy(sourceFile, destFile, true);

                        currentDbFile = destFile;
                        db = new Database(currentDbFile);

                        RefreshTable();
                        RefreshBackupList();

                        MessageBox.Show($"База данных {destFile} успешно импортирована!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при импорте: {ex.Message}");
                        if (db == null && File.Exists(currentDbFile))
                            db = new Database(currentDbFile);
                    }
                }
            }
        }

        /// <summary>
        /// Обработчик кнопки удаления базы данных.
        /// Удаляет текущий файл БД и создает новую пустую базу данных по умолчанию.
        /// </summary>
        private void btnDeleteDb_Click(object sender, EventArgs e)
        {
            if (!File.Exists(currentDbFile))
            {
                MessageBox.Show("Файл базы данных не найден.");
                return;
            }

            var result = MessageBox.Show(
                $"Удалить базу данных?\n\n{currentDbFile}\n\n" +
                "Файл будет безвозвратно удален!",
                "Удаление БД",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                db = null;
                GC.Collect();
                GC.WaitForPendingFinalizers();

                File.Delete(currentDbFile);

                currentDbFile = "students.db";
                db = new Database(currentDbFile);
                db.CreateDatabase();

                RefreshTable();
                RefreshBackupList();

                MessageBox.Show("База данных удалена. Создана новая пустая база.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении БД: {ex.Message}");
                if (db == null) db = new Database(currentDbFile);
            }
        }
    }
}