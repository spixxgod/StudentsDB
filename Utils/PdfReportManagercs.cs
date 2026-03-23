#pragma warning disable CS0618
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Drawing.Layout;
using System.Collections.Generic;
using System;
using PdfSharp.Fonts;
using System.IO;
using StudentsDB.Entities;

namespace StudentsDB.Utils
{
    /// <summary>
    /// Статический класс для создания PDF-отчёта об успеваемости.
    /// Использует библиотеку PdfSharp для генерации документа с таблицей данных.
    /// </summary>
    public static class PdfReportManager
    {

        /// <summary>
        /// Генерирует PDF-отчет со списком студентов и их оценками.
        /// Создает документ с таблицей, содержащей колонки: ФИО, Факультет, Семестр,
        /// Специальность, Предмет, Оценка.
        /// </summary>
        /// <param name="grades">Список записей об успеваемости студентов</param>
        /// <param name="filePath">Путь для сохранения PDF-файла</param>
        public static void GenerateReport(List<Student> grades, string filePath)
        {
            // Создаем новый PDF-документ
            var document = new PdfDocument();
            var page = document.AddPage();                // Добавляем первую страницу
            var gfx = XGraphics.FromPdfPage(page);        // Создаем графический контекст
            var tf = new XTextFormatter(gfx);              // Форматировщик текста

            // Определяем шрифты для заголовков и основного текста
            var fontHeader = new XFont("Arial", 10, XFontStyleEx.Bold);
            var fontRegular = new XFont("Arial", 9);

            // Настройки отступов и высоты строк
            double margin = 30;
            double y = margin;
            double rowHeight = 20;

            // Рисуем заголовок отчета
            gfx.DrawString("ОТЧЕТ ПО УСПЕВАЕМОСТИ СТУДЕНТОВ", fontHeader, XBrushes.Black,
                new XRect(0, y, page.Width.Point, 30), XStringFormats.TopCenter);
            y += 30;

            // Определяем ширину колонок в пунктах
            double[] columnWidths = {
                120, 80, 45, 100, 100, 45
            };

            // Заголовки колонок
            string[] headers = {
                "ФИО студента",
                "Факультет",
                "Сем.",
                "Специальность",
                "Предмет",
                "Оц."
            };

            double xStart = margin;
            double x = xStart;

            // Рисуем заголовки таблицы
            for (int i = 0; i < headers.Length; i++)
            {
                // Рисуем фон ячейки
                gfx.DrawRectangle(XPens.Black, XBrushes.LightGray,
                    XUnit.FromPoint(x).Point, XUnit.FromPoint(y).Point,
                    XUnit.FromPoint(columnWidths[i]).Point, XUnit.FromPoint(rowHeight).Point);

                // Рисуем текст заголовка по центру
                tf.Alignment = XParagraphAlignment.Center;
                tf.DrawString(headers[i], fontHeader, XBrushes.Black,
                    new XRect(
                        XUnit.FromPoint(x).Point,
                        XUnit.FromPoint(y).Point,
                        XUnit.FromPoint(columnWidths[i]).Point,
                        XUnit.FromPoint(rowHeight).Point
                    ));
                x += columnWidths[i];
            }
            y += rowHeight;

            // Рисуем разделительную линию
            gfx.DrawLine(XPens.Black,
                XUnit.FromPoint(xStart).Point, XUnit.FromPoint(y).Point,
                XUnit.FromPoint(xStart + columnWidths.Sum()).Point, XUnit.FromPoint(y).Point);
            y += 2;

            int rowCount = 0;

            // Выводим данные построчно
            foreach (var student in grades)
            {
                rowCount++;

                // Если на странице накопилось больше 30 строк, создаем новую страницу
                if (rowCount > 30)
                {
                    page = document.AddPage();
                    gfx = XGraphics.FromPdfPage(page);
                    tf = new XTextFormatter(gfx);
                    y = margin;
                    rowCount = 0;

                    // Перерисовываем заголовки на новой странице
                    x = xStart;
                    for (int i = 0; i < headers.Length; i++)
                    {
                        gfx.DrawRectangle(XPens.Black, XBrushes.LightGray,
                            XUnit.FromPoint(x).Point, XUnit.FromPoint(y).Point,
                            XUnit.FromPoint(columnWidths[i]).Point, XUnit.FromPoint(rowHeight).Point);

                        tf.Alignment = XParagraphAlignment.Center;
                        tf.DrawString(headers[i], fontHeader, XBrushes.Black,
                            new XRect(
                                XUnit.FromPoint(x).Point,
                                XUnit.FromPoint(y).Point,
                                XUnit.FromPoint(columnWidths[i]).Point,
                                XUnit.FromPoint(rowHeight).Point
                            ));
                        x += columnWidths[i];
                    }
                    y += rowHeight;
                    gfx.DrawLine(XPens.Black,
                        XUnit.FromPoint(xStart).Point, XUnit.FromPoint(y).Point,
                        XUnit.FromPoint(xStart + columnWidths.Sum()).Point, XUnit.FromPoint(y).Point);
                    y += 2;
                }

                // Обрезаем длинные строки, чтобы они помещались в ячейки
                string fullName = student.FullName.Length > 25 ?
                    student.FullName.Substring(0, 22) + "..." : student.FullName;

                string faculty = student.Faculty.Length > 15 ?
                    student.Faculty.Substring(0, 12) + "..." : student.Faculty;

                string speciality = student.Speciality.Length > 20 ?
                    student.Speciality.Substring(0, 17) + "..." : student.Speciality;

                string subject = student.Subject.Length > 20 ?
                    student.Subject.Substring(0, 17) + "..." : student.Subject;

                // Формируем массив данных для текущей строки
                string[] cells = {
                    fullName,
                    faculty,
                    student.Semester.ToString(),
                    speciality,
                    subject,
                    student.Grade.ToString()
                };

                x = xStart;

                // Рисуем ячейки строки
                for (int i = 0; i < cells.Length; i++)
                {
                    // Рисуем границы ячейки
                    gfx.DrawRectangle(XPens.Black,
                        XUnit.FromPoint(x).Point, XUnit.FromPoint(y).Point,
                        XUnit.FromPoint(columnWidths[i]).Point, XUnit.FromPoint(rowHeight).Point);

                    // Выравнивание: для оценки - по центру, для остальных - по левому краю
                    if (i == 5)
                    {
                        tf.Alignment = XParagraphAlignment.Center;
                    }
                    else
                    {
                        tf.Alignment = XParagraphAlignment.Left;
                    }

                    // Рисуем текст с небольшим отступом внутри ячейки
                    tf.DrawString(cells[i], fontRegular, XBrushes.Black,
                        new XRect(
                            XUnit.FromPoint(x + 2).Point,
                            XUnit.FromPoint(y + 2).Point,
                            XUnit.FromPoint(columnWidths[i] - 4).Point,
                            XUnit.FromPoint(rowHeight - 4).Point
                        ));
                    x += columnWidths[i];
                }
                y += rowHeight;
            }

            // Рисуем завершающую линию таблицы
            y += 5;
            gfx.DrawLine(XPens.Black,
                XUnit.FromPoint(xStart).Point, XUnit.FromPoint(y).Point,
                XUnit.FromPoint(xStart + columnWidths.Sum()).Point, XUnit.FromPoint(y).Point);

            // Сохраняем документ
            document.Save(filePath);
        }
    }

   
        
}
#pragma warning restore CS0618