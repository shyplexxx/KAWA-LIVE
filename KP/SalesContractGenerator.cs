using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace KP
{
    public class SalesContractGenerator
    {
        private readonly string _connStr;

        public SalesContractGenerator(string connectionString)
        {
            _connStr = connectionString;
        }

        public void GenerateAndOpenContract(int orderId, string filePath)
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
                doc.MarginTop = 45f;
                doc.MarginBottom = 45f;
                doc.MarginLeft = 50f;
                doc.MarginRight = 50f;

                // 1. Заголовок
                doc.InsertParagraph($"ДОГОВОР КУПЛИ-ПРОДАЖИ МОТОТЕХНИКИ № {orderId}")
                    .Font("Times New Roman").FontSize(14).Bold()
                    .Color(Color.FromArgb(31, 78, 120))
                    .SpacingAfter(10)
                    .Alignment = Alignment.center;

                // 2. Город и дата
                var headerTable = doc.AddTable(1, 2);
                headerTable.Design = TableDesign.None;
                headerTable.Alignment = Alignment.center;
                headerTable.SetWidths(new float[] { 247f, 248f });

                headerTable.Rows[0].Cells[0].Paragraphs[0]
                    .Append("г. Заволжье").Font("Times New Roman").FontSize(11);

                var rightCellPara = headerTable.Rows[0].Cells[1].Paragraphs[0];
                rightCellPara.Append($"«{orderDate:dd}» {orderDate:MMMM yyyy} г.").Font("Times New Roman").FontSize(11);
                rightCellPara.Alignment = Alignment.right;
                doc.InsertTable(headerTable);

                // 3. Преамбула
                var preamble = doc.InsertParagraph();
                preamble.Font("Times New Roman").FontSize(11).SpacingBefore(12).SpacingAfter(10);
                preamble.Alignment = Alignment.both;
                preamble.Append("Мотосалон «KAWA-LIFE», именуемый в дальнейшем ");
                preamble.Append("«Продавец»").Bold();
                preamble.Append($", в лице продавца {employeeFio}, действующего на основании должностной инструкции, с одной стороны, и гражданин(ка) ");
                preamble.Append(clientFio).Bold();
                preamble.Append(", именуемый(ая) в дальнейшем ");
                preamble.Append("«Покупатель»").Bold();
                preamble.Append(", с другой стороны, заключили настоящий Договор о нижеследующем:");

                // 4. Предмет договора
                doc.InsertParagraph("1. ПРЕДМЕТ ДОГОВОРА")
                    .Font("Times New Roman").FontSize(11.5).Bold()
                    .SpacingBefore(6).SpacingAfter(4);

                var sec1 = doc.InsertParagraph();
                sec1.Font("Times New Roman").FontSize(11).SpacingAfter(8);
                sec1.Alignment = Alignment.both;
                sec1.Append("1.1. Продавец обязуется передать в собственность Покупателя, а Покупатель обязуется принять и оплатить следующую мототехнику (далее — «Товар»):");

                // 5. Таблица товаров
                int rowsCount = dt.Rows.Count + 1;
                var table = doc.AddTable(rowsCount, 6);
                table.Design = TableDesign.LightGridAccent1;
                table.Alignment = Alignment.center;
                table.SetWidths(new float[] { 28f, 72f, 165f, 80f, 65f, 85f });

                string[] headers = { "№", "Артикул", "Марка и модель", "Категория ТС", "Кол-во", "Стоимость" };
                for (int c = 0; c < headers.Length; c++)
                {
                    table.Rows[0].Cells[c].Paragraphs[0]
                        .Append(headers[c]).Bold().Font("Times New Roman").FontSize(10);
                }

                decimal grandTotal = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow r = dt.Rows[i];
                    int rowIndex = i + 1;

                    string article = r["OrderProductArticle"].ToString();
                    string modelFull = $"{r["MarkName"]} {r["ModelName"]}";
                    string category = r["CategoryCarName"].ToString();
                    int count = Convert.ToInt32(r["OrderProductCount"]);
                    decimal fullPrice = Convert.ToDecimal(r["OrderProductFullPrice"]);
                    grandTotal += fullPrice;

                    table.Rows[rowIndex].Cells[0].Paragraphs[0].Append((i + 1).ToString()).Font("Times New Roman").FontSize(10);
                    table.Rows[rowIndex].Cells[1].Paragraphs[0].Append(article).Font("Times New Roman").FontSize(10);
                    table.Rows[rowIndex].Cells[2].Paragraphs[0].Append(modelFull).Font("Times New Roman").FontSize(10);
                    table.Rows[rowIndex].Cells[3].Paragraphs[0].Append(category).Font("Times New Roman").FontSize(10);
                    table.Rows[rowIndex].Cells[4].Paragraphs[0].Append($"{count} шт.").Font("Times New Roman").FontSize(10);
                    table.Rows[rowIndex].Cells[5].Paragraphs[0].Append($"{fullPrice:N2} ₽").Font("Times New Roman").FontSize(10);
                }

                doc.InsertTable(table);

                // 6. Цена и оплата
                doc.InsertParagraph("2. ЦЕНА ДОГОВОРА И ПОРЯДОК ОПЛАТЫ")
                    .Font("Times New Roman").FontSize(11.5).Bold()
                    .SpacingBefore(10).SpacingAfter(4);

                var sec2 = doc.InsertParagraph();
                sec2.Font("Times New Roman").FontSize(11).SpacingAfter(8);
                sec2.Alignment = Alignment.both;
                sec2.Append("2.1. Общая стоимость Товара по настоящему Договору составляет ");
                sec2.Append($"{grandTotal:N2} руб.").Bold();
                sec2.AppendLine(" (НДС не облагается).");
                sec2.Append("2.2. Оплата производится Покупателем в полном объеме в момент подписания настоящего Договора.");

                // 7. Передача и гарантии
                doc.InsertParagraph("3. ПЕРЕДАЧА ТОВАРА И ОТВЕТСТВЕННОСТЬ СТОРОН")
                    .Font("Times New Roman").FontSize(11.5).Bold()
                    .SpacingBefore(6).SpacingAfter(4);

                var sec3 = doc.InsertParagraph();
                sec3.Font("Times New Roman").FontSize(11).SpacingAfter(12);
                sec3.Alignment = Alignment.both;
                sec3.AppendLine("3.1. Продавец гарантирует, что передаваемый Товар является новым, свободным от прав третьих лиц и в залоге не состоит.");
                sec3.Append("3.2. Право собственности на Товар и риск его случайной гибели переходят к Покупателю с момента передачи Товара и подписания настоящего Договора.");

                // 8. Подписи сторон
                doc.InsertParagraph("4. ПОДПИСИ СТОРОН")
                    .Font("Times New Roman").FontSize(11.5).Bold()
                    .SpacingBefore(6).SpacingAfter(8);

                var signTable = doc.AddTable(2, 2);
                signTable.Design = TableDesign.None;
                signTable.Alignment = Alignment.center;
                signTable.SetWidths(new float[] { 247f, 248f });

                signTable.Rows[0].Cells[0].Paragraphs[0].Append("ПРОДАВЕЦ:").Bold().Font("Times New Roman").FontSize(11);
                signTable.Rows[0].Cells[1].Paragraphs[0].Append("ПОКУПАТЕЛЬ:").Bold().Font("Times New Roman").FontSize(11);

                signTable.Rows[1].Cells[0].Paragraphs[0].Append($"\n________________ / {employeeFio} /\nМ.П.").Font("Times New Roman").FontSize(10.5);
                signTable.Rows[1].Cells[1].Paragraphs[0].Append($"\n________________ / {clientFio} /").Font("Times New Roman").FontSize(10.5);

                doc.InsertTable(signTable);
                doc.Save();
            }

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
                    md.ModelName,
                    cat.CategoryCarName
                FROM `order` o
                JOIN client c ON o.OrderCleintID = c.CleintID
                JOIN employee e ON o.OrderEmployeeID = e.EmployeeID
                JOIN orderproduct op ON o.OrderID = op.OrderID
                JOIN product p ON op.OrderProductArticle = p.ProductArticle
                JOIN model md ON p.ProductModelID = md.ModelID
                JOIN mark_category mc ON md.MarkCategoryID = mc.MarkCategoryID
                JOIN mark mk ON mc.MarkID = mk.MarkID
                JOIN categorycar cat ON mc.CategoryID = cat.CategoryCarID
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
