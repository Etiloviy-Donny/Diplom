using System;
using System.IO;
using System.Threading.Tasks;
using CourseProject.API.Data;
using CourseProject.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace CourseProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Администратор,Administrator,Менеджер,Manager")]
    public class ImportController : ControllerBase
    {
        private readonly AppDbContext _context;

        static ImportController()
        {
            ExcelPackage.License.SetNonCommercialOrganization("CourseProject");
        }

        public ImportController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("excel")]
        public async Task<IActionResult> ImportExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Файл не выбран" });

            int imported = 0, skipped = 0, errors = 0;

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);

                using (var package = new ExcelPackage(stream))
                {
                    var ws = package.Workbook.Worksheets[0];
                    if (ws.Dimension == null)
                        return BadRequest(new { message = "Файл пуст" });

                    int rowCount = ws.Dimension.Rows;
                    int colCount = ws.Dimension.Columns;

                    // Определяем заголовки из первой строки
                    var headers = new string[colCount];
                    for (int col = 1; col <= colCount; col++)
                    {
                        headers[col - 1] = ws.Cells[1, col].Value?.ToString()?.Trim() ?? "";
                    }

                    // Находим индексы колонок по заголовкам
                    int addrIdx = FindColumnIndex(headers, "Адрес", "Address");
                    int phoneIdx = FindColumnIndex(headers, "Телефон", "Phone", "Telephone");
                    int countersIdx = FindColumnIndex(headers, "Счетчики", "CountersNumber", "Counters", "КоличествоСчетчиков");
                    int commentIdx = FindColumnIndex(headers, "Комментарий", "Comment");
                    int masterIdx = FindColumnIndex(headers, "Мастер", "Master");
                    int statusIdx = FindColumnIndex(headers, "Статус", "Status");

                    // Если адрес не найден — ошибка
                    if (addrIdx < 0)
                        return BadRequest(new { message = "Колонка 'Адрес' не найдена в файле" });

                    for (int row = 2; row <= rowCount; row++)
                    {
                        try
                        {
                            // Получаем значения по индексам колонок
                            string address = GetCellValue(ws, row, addrIdx);

                            if (string.IsNullOrWhiteSpace(address))
                            {
                                skipped++;
                                continue;
                            }

                            string phone = GetCellValue(ws, row, phoneIdx);
                            string comment = GetCellValue(ws, row, commentIdx);
                            string master = GetCellValue(ws, row, masterIdx);
                            string status = GetCellValue(ws, row, statusIdx);

                            int counters = 1;
                            if (countersIdx >= 0)
                            {
                                int.TryParse(GetCellValue(ws, row, countersIdx), out counters);
                                if (counters <= 0) counters = 1;
                            }

                            if (string.IsNullOrWhiteSpace(status))
                                status = "На рассмотрении";

                            // Создаём или находим пользователя
                            int userId = await GetOrCreateUserAsync(phone);

                            var request = new Request
                            {
                                RequestDate = DateTime.Now,
                                Address = address,
                                CountersNumber = counters,
                                TelephoneNumber = phone,
                                Comment = comment,
                                Master = master,
                                Status = status,
                                IdUser = userId
                            };

                            _context.Requests.Add(request);
                            imported++;
                        }
                        catch
                        {
                            errors++;
                        }
                    }

                    await _context.SaveChangesAsync();
                }
            }

            return Ok(new
            {
                importedCount = imported,
                skippedCount = skipped,
                errorCount = errors
            });
        }

        [HttpGet("template")]
        public IActionResult DownloadTemplate()
        {
            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Шаблон");

                ws.Cells[1, 1].Value = "Адрес";
                ws.Cells[1, 2].Value = "Телефон";
                ws.Cells[1, 3].Value = "КоличествоСчетчиков";
                ws.Cells[1, 4].Value = "Комментарий";
                ws.Cells[1, 5].Value = "Мастер";
                ws.Cells[1, 6].Value = "Статус";

                ws.Cells[2, 1].Value = "ул. Примерная, д. 1";
                ws.Cells[2, 2].Value = "+79001234567";
                ws.Cells[2, 3].Value = 2;
                ws.Cells[2, 4].Value = "Пример комментария";
                ws.Cells[2, 5].Value = "";
                ws.Cells[2, 6].Value = "На рассмотрении";

                ws.Cells["A1:F1"].Style.Font.Bold = true;
                ws.Cells.AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                return File(stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "template_import.xlsx");
            }
        }

        // Вспомогательные методы
        private int FindColumnIndex(string[] headers, params string[] names)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                foreach (var name in names)
                {
                    if (headers[i].Equals(name, StringComparison.OrdinalIgnoreCase))
                        return i;
                }
            }
            return -1; // Не найдено
        }

        private string GetCellValue(ExcelWorksheet ws, int row, int col)
        {
            if (col < 0) return null;
            return ws.Cells[row, col + 1].Value?.ToString()?.Trim();
        }

        private async Task<int> GetOrCreateUserAsync(string phone)
        {
            if (!string.IsNullOrWhiteSpace(phone))
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.TelephoneNumber == phone);
                if (user != null) return user.IdUser;
            }

            var guest = new User
            {
                UserLogin = $"import_{DateTime.Now.Ticks}",
                UserPassword = "guest",
                UserSurname = "Гость",
                UserName = "Пользователь",
                TelephoneNumber = phone ?? "0000000000",
                IdRole = 4
            };

            _context.Users.Add(guest);
            await _context.SaveChangesAsync();
            return guest.IdUser;
        }
    }
}