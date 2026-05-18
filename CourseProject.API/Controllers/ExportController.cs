using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CourseProject.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace CourseProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ExportController : ControllerBase
    {
        private readonly AppDbContext _context;

        static ExportController()
        { 
            ExcelPackage.License.SetNonCommercialOrganization("CourseProject");
        }

        public ExportController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("excel")]
        public async Task<IActionResult> ExportExcel()
        {
            var requests = await _context.Requests
                .Include(r => r.User)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Заявки");

                // Заголовки
                ws.Cells[1, 1].Value = "№";
                ws.Cells[1, 2].Value = "Дата";
                ws.Cells[1, 3].Value = "Адрес";
                ws.Cells[1, 4].Value = "Клиент";
                ws.Cells[1, 5].Value = "Телефон";
                ws.Cells[1, 6].Value = "Счетчики";
                ws.Cells[1, 7].Value = "Комментарий";
                ws.Cells[1, 8].Value = "Мастер";
                ws.Cells[1, 9].Value = "Статус";

                // Данные
                for (int i = 0; i < requests.Count; i++)
                {
                    var r = requests[i];
                    ws.Cells[i + 2, 1].Value = r.IdRequest;
                    ws.Cells[i + 2, 2].Value = r.RequestDate.ToString("dd.MM.yyyy");
                    ws.Cells[i + 2, 3].Value = r.Address;
                    ws.Cells[i + 2, 4].Value = r.User?.FullName ?? "Неизвестно";
                    ws.Cells[i + 2, 5].Value = r.TelephoneNumber;
                    ws.Cells[i + 2, 6].Value = r.CountersNumber;
                    ws.Cells[i + 2, 7].Value = r.Comment;
                    ws.Cells[i + 2, 8].Value = r.Master ?? "Не назначен";
                    ws.Cells[i + 2, 9].Value = r.Status;
                }

                ws.Cells.AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                return File(stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"Заявки_{DateTime.Now:yyyyMMdd}.xlsx");
            }
        }

        [HttpGet("csv")]
        public async Task<IActionResult> ExportCsv()
        {
            var requests = await _context.Requests
                .Include(r => r.User)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("№;Дата;Адрес;Клиент;Телефон;Счетчики;Комментарий;Мастер;Статус");

            foreach (var r in requests)
            {
                sb.AppendLine($"{r.IdRequest};{r.RequestDate:dd.MM.yyyy};{r.Address};{r.User?.FullName};{r.TelephoneNumber};{r.CountersNumber};{r.Comment};{r.Master ?? "Не назначен"};{r.Status}");
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", $"Заявки_{DateTime.Now:yyyyMMdd}.csv");
        }
    }
}