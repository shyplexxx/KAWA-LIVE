using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Document.NET;
using Xceed.Words.NET;
using System.Drawing;

namespace KP
{
    public class OrderReceiptGenerator
    {
        private readonly string _connStr;

        public OrderReceiptGenerator(string connectionString)
        {
            _connStr = connectionString;
        }

        public void GenerateAndOpenReceipt(int orderId, string filePath)
        {
            DataTable dt = LoadOrderDetails(orderId);
            if (dt.Rows.Count == 0)
            {
                throw new Exception($"Заказ №{orderId} не найден в базе данных.");
            }

            DataRow firstRow = dt.Rows[0];
            DateTime orderDate = Convert.ToDateTime(firstRow["OrderDate"]);
            string clientFio = firstRow["ClentFIO"].ToString();
            string employeeFio = firstRow["EmployeeFIO"].ToString();

            using (var doc = DocX.Create(filePath))
            {
                // Настройка полей страницы (аккуратный формат чека/накладной)
                doc.MarginTop = 40f;
                doc.MarginBottom = 40f;
                doc.MarginLeft = 50f;
                doc.MarginRight = 50f;

                // 1. Шапка организации и заголовок чека
                doc.InsertParagraph("МОТОСАЛОН «KAWA-LIFE»")
                    .Font("Segoe UI").FontSize(14).Bold()
                    .Alignment = Alignment.center;

                doc.InsertParagraph($"ТОВАРНЫЙ ЧЕК № {orderId}")
                    .Font("Segoe UI").FontSize(16).Bold()
                    .Color(Color.FromArgb(31, 78, 120))
                    .SpacingBefore(5).SpacingAfter(10)
                    .Alignment = Alignment.center;

                // 2. Информация о заказе
                var infoPara = doc.InsertParagraph();
                infoPara.Font("Segoe UI").FontSize(10.5).SpacingAfter(12);
                infoPara.Append("Дата оформления: ").Bold();
                infoPara.AppendLine($"{orderDate:dd.MM.yyyy HH:mm}");
                infoPara.Append(" Покупатель: ").Bold();
                infoPara.AppendLine(clientFio);
                infoPara.Append(" Продавец: ").Bold();
                infoPara.Append(employeeFio);

                // 3. Таблица товаров
                int rowsCount = dt.Rows.Count + 1;
                var table = doc.AddTable(rowsCount, 6);
                table.Design = TableDesign.LightGridAccent1;
                table.Alignment = Alignment.center;

                // Задаем точную ширину каждого из 6 столбцов (сумма = 495 пунктов — вся ширина листа А4)
                table.SetWidths(new float[] { 30f, 75f, 180f, 55f, 75f, 80f });

                // Заголовки колонок
                string[] headers = { "№", "Артикул", "Наименование (Марка, Модель)", "Кол-во", "Цена за ед.", "Сумма" };
                for (int c = 0; c < headers.Length; c++)
                {
                    table.Rows[0].Cells[c].Paragraphs[0]
                        .Append(headers[c]).Bold().Font("Segoe UI").FontSize(9.5);
                }

                // Заполнение позиций заказа
                decimal grandTotal = 0;
                int totalItems = 0;

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow r = dt.Rows[i];
                    int rowIndex = i + 1;

                    string article = r["OrderProductArticle"].ToString();
                    string productName = $"{r["MarkName"]} {r["ModelName"]}";
                    int count = Convert.ToInt32(r["OrderProductCount"]);
                    decimal fullPrice = Convert.ToDecimal(r["OrderProductFullPrice"]);
                    decimal unitPrice = count > 0 ? fullPrice / count : 0;

                    grandTotal += fullPrice;
                    totalItems += count;

                    table.Rows[rowIndex].Cells[0].Paragraphs[0].Append((i + 1).ToString()).Font("Segoe UI").FontSize(9.5);
                    table.Rows[rowIndex].Cells[1].Paragraphs[0].Append(article).Font("Segoe UI").FontSize(9.5);
                    table.Rows[rowIndex].Cells[2].Paragraphs[0].Append(productName).Font("Segoe UI").FontSize(9.5);
                    table.Rows[rowIndex].Cells[3].Paragraphs[0].Append($"{count} шт.").Font("Segoe UI").FontSize(9.5);
                    table.Rows[rowIndex].Cells[4].Paragraphs[0].Append($"{unitPrice:N2} ₽").Font("Segoe UI").FontSize(9.5);
                    table.Rows[rowIndex].Cells[5].Paragraphs[0].Append($"{fullPrice:N2} ₽").Font("Segoe UI").FontSize(9.5);
                }

                doc.InsertTable(table);

                // 4. Итоговый блок
                var totalPara = doc.InsertParagraph();
                totalPara.Font("Segoe UI").FontSize(11).SpacingBefore(12).SpacingAfter(20);
                totalPara.Alignment = Alignment.right;
                totalPara.Append($"Всего наименований: {dt.Rows.Count} (единиц техники: {totalItems} шт.)\n").FontSize(10);
                totalPara.Append($"ИТОГО К ОПЛАТЕ: {grandTotal:N2} ₽").Bold().FontSize(13).Color(Color.FromArgb(31, 78, 120));

                // 5. Подписи сторон
                var signPara = doc.InsertParagraph();
                signPara.Font("Segoe UI").FontSize(10).SpacingBefore(15);
                signPara.AppendLine("Товар получен в полной комплектации, претензий к внешнему виду не имею.");
                signPara.SpacingAfter(15);

                var signTable = doc.AddTable(1, 2);
                signTable.Design = TableDesign.None;
                signTable.Alignment = Alignment.center;
                signTable.SetWidths(new float[] { 247f, 248f });
                signTable.Rows[0].Cells[0].Paragraphs[0].Append("Продавец: ______________ / " + employeeFio).Font("Segoe UI").FontSize(10);
                signTable.Rows[0].Cells[1].Paragraphs[0].Append("Покупатель: ______________ / " + clientFio).Font("Segoe UI").FontSize(10);
                doc.InsertTable(signTable);

                doc.Save();
            }

            // Открываем сформированный чек в Word (для просмотра или отправки на печать Ctrl+P)
            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }

        private DataTable LoadOrderDetails(int orderId)
        {
            string query = @"
                SELECT 
                    o.OrderID,
                    o.OrderDate,
                    c.ClentFIO,
                    e.EmployeeFIO,
                    op.OrderProductArticle,
                    op.OrderProductCount,
                    op.OrderProductFullPrice,
                    mk.MarkName,
                    md.ModelName
                FROM `order` o
                JOIN client c ON o.OrderCleintID = c.CleintID
                JOIN employee e ON o.OrderEmployeeID = e.EmployeeID
                JOIN orderproduct op ON o.OrderID = op.OrderID
                JOIN product p ON op.OrderProductArticle = p.ProductArticle
                JOIN model md ON p.ProductModelID = md.ModelID
                JOIN mark_category mc ON md.MarkCategoryID = mc.MarkCategoryID
                JOIN mark mk ON mc.MarkID = mk.MarkID
                WHERE o.OrderID = @orderId;";

            using (var con = new MySqlConnection(_connStr))
            using (var cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@orderId", orderId);
                using (var da = new MySqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
    }
}
