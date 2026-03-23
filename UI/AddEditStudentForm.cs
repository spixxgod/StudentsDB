using System;
using System.Windows.Forms;
using StudentsDB.DB;
using StudentsDB.Entities;

namespace StudentsDB.UI
{
    /// <summary>
    /// Форма для добавления новой записи или редактирования существующей.
    /// Принимает в конструкторе объект Database, MainForm и опционально студента для редактирования.
    /// </summary>
    public partial class AddEditStudentForm : Form
    {
        private Database db;           // Объект для работы с базой данных
        private MainForm mainForm;     // Ссылка на главную форму для обновления данных
        private Student? studentToEdit; // Объект редактируемого студента (null при добавлении)

        /// <summary>
        /// Конструктор формы добавления/редактирования.
        /// Инициализирует компоненты, настраивает ComboBox-ы,
        /// заполняет поля данными при редактировании.
        /// </summary>
        /// <param name="database">Объект для работы с БД</param>
        /// <param name="form">Ссылка на главную форму</param>
        /// <param name="student">Объект студента (для редактирования) или null (для добавления)</param>
        public AddEditStudentForm(Database database, MainForm form, Student? student = null)
        {
            InitializeComponent();
            db = database;
            mainForm = form;
            studentToEdit = student;

            // Настройка ComboBox для семестров и оценок
            comboBoxSemester.Items.AddRange(new object[] { 1, 2, 3, 4, 5, 6, 7, 8 });
            comboBoxGrade.Items.AddRange(new object[] { 2, 3, 4, 5 });
            comboBoxSemester.SelectedIndex = 0;
            comboBoxGrade.SelectedIndex = 2; // по умолчанию 4

            if (studentToEdit != null)
            {
                // Режим редактирования
                this.Text = "Редактирование записи";
                btnSave.Text = "Обновить";

                textBoxFullName.Text = studentToEdit.FullName;
                textBoxFaculty.Text = studentToEdit.Faculty;
                comboBoxSemester.SelectedItem = studentToEdit.Semester;
                textBoxSpeciality.Text = studentToEdit.Speciality;
                textBoxSubject.Text = studentToEdit.Subject;
                comboBoxGrade.SelectedItem = studentToEdit.Grade;
            }
            else
            {
                // Режим добавления
                this.Text = "Добавление записи";
                btnSave.Text = "Добавить";
            }
        }

        /// <summary>
        /// Обработчик кнопки сохранения.
        /// Выполняет валидацию введенных данных, затем добавляет новую запись
        /// или обновляет существующую в зависимости от режима работы.
        /// После успешного сохранения обновляет главную таблицу и закрывает форму.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Проверка заполнения полей
            if (string.IsNullOrWhiteSpace(textBoxFullName.Text))
            {
                MessageBox.Show("Введите ФИО студента");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxFaculty.Text))
            {
                MessageBox.Show("Введите факультет");
                return;
            }

            if (comboBoxSemester.SelectedItem == null)
            {
                MessageBox.Show("Выберите семестр");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxSpeciality.Text))
            {
                MessageBox.Show("Введите специальность");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxSubject.Text))
            {
                MessageBox.Show("Введите предмет");
                return;
            }

            if (comboBoxGrade.SelectedItem == null)
            {
                MessageBox.Show("Выберите оценку");
                return;
            }

            try
            {
                if (studentToEdit == null)
                {
                    // Режим добавления новой записи
                    var student = new Student
                    {
                        FullName = textBoxFullName.Text.Trim(),
                        Faculty = textBoxFaculty.Text.Trim(),
                        Semester = (int)comboBoxSemester.SelectedItem,
                        Speciality = textBoxSpeciality.Text.Trim(),
                        Subject = textBoxSubject.Text.Trim(),
                        Grade = (int)comboBoxGrade.SelectedItem
                    };
                    db.AddGrade(student);
                }
                else
                {
                    // Режим обновления существующей записи
                    studentToEdit.FullName = textBoxFullName.Text.Trim();
                    studentToEdit.Faculty = textBoxFaculty.Text.Trim();
                    studentToEdit.Semester = (int)comboBoxSemester.SelectedItem;
                    studentToEdit.Speciality = textBoxSpeciality.Text.Trim();
                    studentToEdit.Subject = textBoxSubject.Text.Trim();
                    studentToEdit.Grade = (int)comboBoxGrade.SelectedItem;
                    db.UpdateGrade(studentToEdit);
                }

                // Обновляем таблицу на главной форме
                mainForm.RefreshTable();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        /// <summary>
        /// Обработчик кнопки отмены.
        /// Просто закрывает форму без сохранения изменений.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}