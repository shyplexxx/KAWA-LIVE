using System;
using System.Data;
using System.Diagnostics;
using ClosedXML.Excel;
using MySql.Data.MySqlClient;

namespace KP 
{
    public class otchet
    {
        private readonly string _connStr;

        public otchet(string connectionString)
        {
            _connStr = connectionString;
        }

        public void ExportFullReport(string filePath)
        {
            DataTable dt = LoadOrdersFromDatabase();

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Отчет по заказам");

                // 1. Шапка отчета
                ws.Cell("A1").Value = "ОТЧЕТ ПО РЕАЛИЗАЦИИ МОТОТЕХНИКИ";
                ws.Range("A1:J1").Merge().Style
                    .Font.SetBold(true)
                    .Font.SetFontSize(14)
                    .Font.SetFontColor(XLColor.FromHtml("#1F4E78"));

                ws.Cell("A2").Value = $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm} | Заказы со статусом «Отменен» исключены из итоговых сумм";
                ws.Range("A2:J2").Merge().Style
                    .Font.SetItalic(true)
                    .Font.SetFontSize(10)
                    .Font.SetFontColor(XLColor.Gray);

                // 2. Вставка таблицы с 4-й строки
                int headerRow = 4;
                var table = ws.Cell(headerRow, 1).InsertTable(dt, "OrdersTable", true);
                table.Theme = XLTableTheme.TableStyleMedium2;

                int firstDataRow = headerRow + 1;
                int lastDataRow = headerRow + dt.Rows.Count;

                // 3. Считаем общую сумму и количество без учета статуса "Отменен" + подсвечиваем отмены
                int grandTotalCount = 0;
                decimal grandTotalSum = 0;

                if (dt.Rows.Count > 0)
                {
                    ws.Range(firstDataRow, 2, lastDataRow, 2).Style.NumberFormat.Format = "dd.mm.yyyy";
                    ws.Range(firstDataRow, 7, lastDataRow, 7).Style.NumberFormat.Format = "#,##0";
                    ws.Range(firstDataRow, 8, lastDataRow, 9).Style.NumberFormat.Format = "#,##0.00 ₽";

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow row = dt.Rows[i];
                        int excelRow = firstDataRow + i;
                        string status = row["Статус"]?.ToString().Trim() ?? "";

                        // Проверяем, является ли заказ отмененным (учитываем "Отменен" и "Отменён")
                        bool isCanceled = status.IndexOf("Отмен", StringComparison.OrdinalIgnoreCase) >= 0;

                        if (isCanceled)
                        {
                            // Выделяем отмененную строку бледно-красным цветом
                            var canceledRange = ws.Range(excelRow, 1, excelRow, 10);
                            canceledRange.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#FCE4D6"));
                            canceledRange.Style.Font.SetFontColor(XLColor.FromHtml("#9C0006"));
                        }
                        else
                        {
                            // Прибавляем к общим итогам только неотмененные заказы
                            grandTotalCount += Convert.ToInt32(row["Кол-во"]);
                            grandTotalSum += Convert.ToDecimal(row["Полная стоимость"]);
                        }
                    }
                }

                // 4. Итоговая строка под таблицей (без учета статуса "Отменен")
                int totalRow = lastDataRow + 1;
                ws.Cell(totalRow, 1).Value = "ИТОГО (БЕЗ УЧЕТА ОТМЕНЕННЫХ):";
                ws.Range(totalRow, 1, totalRow, 6).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

                ws.Cell(totalRow, 7).Value = grandTotalCount;
                ws.Cell(totalRow, 7).Style.NumberFormat.Format = "#,##0";

                ws.Cell(totalRow, 9).Value = grandTotalSum;
                ws.Cell(totalRow, 9).Style.NumberFormat.Format = "#,##0.00 ₽";

                var totalRange = ws.Range(totalRow, 1, totalRow, 10);
                totalRange.Style.Font.SetBold(true);
                totalRange.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#D9E1F2"));
                totalRange.Style.Border.TopBorder = XLBorderStyleValues.Medium;
                totalRange.Style.Border.BottomBorder = XLBorderStyleValues.Double;

                // 5. Сводка продаж по категориям (UTV, ATV, Мотоциклы) также без учета "Отменен"
                int summaryStartRow = totalRow + 3;
                ws.Cell(summaryStartRow, 1).Value = "ПРОДАЖИ ПО КАТЕГОРИЯМ ТС (БЕЗ ОТМЕНЕННЫХ)";
                ws.Range(summaryStartRow, 1, summaryStartRow, 3).Merge().Style
                    .Font.SetBold(true)
                    .Font.SetFontColor(XLColor.White)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#1F4E78"));

                ws.Cell(summaryStartRow + 1, 1).Value = "Категория техники";
                ws.Cell(summaryStartRow + 1, 2).Value = "Продано (шт.)";
                ws.Cell(summaryStartRow + 1, 3).Value = "Выручка по категории";
                ws.Range(summaryStartRow + 1, 1, summaryStartRow + 1, 3).Style
                    .Font.SetBold(true)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#D9E1F2"));

                string[] categories = { "UTV", "ATV", "Мотоциклы" };

                for (int i = 0; i < categories.Length; i++)
                {
                    int currentRow = summaryStartRow + 2 + i;
                    string catName = categories[i];
                    string searchKey = catName.TrimEnd('ы'); // "UTV", "ATV", "Мотоцикл"

                    int catCount = 0;
                    decimal catSum = 0;

                    foreach (DataRow row in dt.Rows)
                    {
                        string status = row["Статус"]?.ToString().Trim() ?? "";
                        string category = row["Категория ТС"]?.ToString().Trim() ?? "";

                        if (status.IndexOf("Отмен", StringComparison.OrdinalIgnoreCase) < 0 &&
                            category.IndexOf(searchKey, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            catCount += Convert.ToInt32(row["Кол-во"]);
                            catSum += Convert.ToDecimal(row["Полная стоимость"]);
                        }
                    }

                    ws.Cell(currentRow, 1).Value = catName;
                    ws.Cell(currentRow, 2).Value = catCount;
                    ws.Cell(currentRow, 3).Value = catSum;

                    ws.Cell(currentRow, 2).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(currentRow, 3).Style.NumberFormat.Format = "#,##0.00 ₽";
                }

                var summaryTableRange = ws.Range(summaryStartRow + 1, 1, summaryStartRow + 1 + categories.Length, 3);
                summaryTableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                summaryTableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Medium;

                // 6. Автоподбор ширины и закрепление шапки
                ws.Columns().AdjustToContents();
                ws.SheetView.FreezeRows(headerRow);

                wb.SaveAs(filePath);
            }

            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }

        private DataTable LoadOrdersFromDatabase()
        {
            string query = @"
                SELECT 
                    o.OrderID AS 'Номер заказа',
                    o.OrderDate AS 'Дата заказа',
                    client.ClentFIO AS 'ФИО клиента',
                    employee.EmployeeFIO AS 'ФИО работника',
                    product.ProductArticle AS 'Артикул',
                    categorycar.CategoryCarName AS 'Категория ТС',
                    orderproduct.OrderProductCount AS 'Кол-во',
                    (orderproduct.OrderProductFullPrice / NULLIF(orderproduct.OrderProductCount, 0)) AS 'Стоимость одного товара',
                    orderproduct.OrderProductFullPrice AS 'Полная стоимость',
                    orderstatus.OrderStatusName AS 'Статус'
                FROM `order` o
                JOIN client ON o.OrderCleintID = client.CleintID
                JOIN employee ON o.OrderEmployeeID = employee.EmployeeID
                JOIN orderproduct ON o.OrderID = orderproduct.OrderProductID
                JOIN product ON orderproduct.OrderProductArticle = product.ProductArticle
                JOIN model ON product.ProductModelID = model.ModelID
                JOIN mark_category ON model.MarkCategoryID = mark_category.MarkCategoryID
                JOIN categorycar ON mark_category.CategoryID = categorycar.CategoryCarID
                JOIN orderstatus ON o.OrderStatusID = orderstatus.OrderStatusID
                ORDER BY o.OrderDate DESC, o.OrderID DESC;";

            using (var con = new MySqlConnection(_connStr))
            using (var da = new MySqlDataAdapter(query, con))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
