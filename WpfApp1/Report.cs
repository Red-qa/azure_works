using System.Collections.ObjectModel;
using System.Drawing;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace WpfApp1
{
   public class Report
    {

        public byte[] Generate(ObservableCollection<TestCaseResult> testCaseResults) {
            var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add("Отчет по тестированию");
            sheet.Cells["B1"].Value = "Тестовый запуск";
            sheet.Cells["B2"].Value = "ID";
            sheet.Cells["C2"].Value = "Название";
            sheet.Cells["D2"].Value = "Результат";
            sheet.Cells["E2"].Value = "Конфигурация";
            sheet.Cells["F2"].Value = "Исполнитель";
            sheet.Cells["G2"].Value = "Дата выполнения";
            sheet.Cells["H2"].Value = "Автотест";
            sheet.Cells["I2"].Value = "Имя автотеста";

            int i = 3;
            var row = 3;
            var column = 2;
            foreach (TestCaseResult tcr in testCaseResults) {
               if (tcr.testRun!=null) sheet.Cells["C1"].Value = tcr.testRun.name;
                
                sheet.Cells[row, column].Value = tcr.id;
                sheet.Cells[row, column + 1].Value = tcr.testCaseTitle;
                sheet.Cells[row, column + 2].Value = tcr.outcome;
                if (tcr.configuration!=null) sheet.Cells[row, column + 3].Value = tcr.configuration.name;
                if (tcr.runBy!=null) sheet.Cells[row, column + 4].Value = tcr.runBy.displayName;
                sheet.Cells[row, column + 5].Value = tcr.completedDate;
                if (tcr.automatedTestName != null && tcr.automatedTestName.Length > 1)
                {
                    sheet.Cells[row, column + 6].Value = "Да";
                    sheet.Cells[row, column + 7].Value = tcr.automatedTestName;

                }
                else sheet.Cells[row, column + 6].Value = "Ручной";

                sheet.Cells[row, column + 2].Style.Fill.PatternType = ExcelFillStyle.Solid;
                if (tcr.outcome.Contains("Passed"))
                { sheet.Cells[row, column + 2].Style.Fill.BackgroundColor.SetColor(Color.Green);
                }
                else sheet.Cells[row, column + 2].Style.Fill.BackgroundColor.SetColor(Color.Red);

                row++;
            }
            sheet.Column(1).AutoFit();
            sheet.Column(2).AutoFit();
            sheet.Column(3).AutoFit();
            sheet.Column(4).AutoFit();
            sheet.Column(5).AutoFit();
            sheet.Column(6).AutoFit();

            return package.GetAsByteArray();
        }
        
    }
}
