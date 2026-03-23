using System;
using System.Windows.Forms;
using StudentsDB.UI;

namespace StudentsDB
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            MessageBox.Show(
               "Автор: Денисов Данила\nГруппа: 23ВП1\nПроект: ИС \"Успеваемость студентов\"",
                "Информация о разработчике",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Application.Run(new MainForm());
        }
    }
}