using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using CourseProject.API.Data;
using CourseProject.Shared.Constants;
using CourseProject.Shared.DTOs.Requests;
using CourseProject.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RequestsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RequestsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<RequestResponseDto>>> GetAll()
        {
            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();

            IQueryable<Request> query = _context.Requests
                .Include(r => r.User)
                .ThenInclude(u => u.Role) // ✅ Добавьте это
                .AsQueryable();

            // Фильтрация по роли
            if (userRole == "Клиент" || userRole == "Client")
                query = query.Where(r => r.IdUser == userId);
            else if (userRole == "Мастер" || userRole == "Master")
                query = query.Where(r => r.Master == GetCurrentUserFullName());

            var requests = await query
                .OrderByDescending(r => r.RequestDate)
                .Select(r => new RequestResponseDto
                {
                    IdRequest = r.IdRequest,
                    RequestDate = r.RequestDate,
                    Address = r.Address,
                    ClientName = r.User != null ? r.User.FullName : "Неизвестно",
                    TelephoneNumber = r.TelephoneNumber,
                    CountersNumber = r.CountersNumber,
                    Comment = r.Comment,
                    Master = r.Master ?? "Не назначен",
                    Status = r.Status
                })
                .ToListAsync();

            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RequestResponseDto>> GetById(int id)
        {
            var request = await _context.Requests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.IdRequest == id);

            if (request == null)
                return NotFound();

            if (!HasAccessToRequest(request))
                return Forbid();

            return Ok(MapToDto(request));
        }

        [HttpPost]
        public async Task<ActionResult<RequestResponseDto>> Create(CreateRequestDto dto)
        {
            var request = new Request
            {
                RequestDate = DateTime.Now,
                Address = dto.Address,
                CountersNumber = dto.CountersNumber,
                TelephoneNumber = dto.TelephoneNumber,
                Comment = dto.Comment,
                IdUser = GetCurrentUserId(),
                Status = RequestStatuses.UnderReview
            };

            _context.Requests.Add(request);
            await _context.SaveChangesAsync();
            await _context.Entry(request).Reference(r => r.User).LoadAsync();

            return CreatedAtAction(nameof(GetById), new { id = request.IdRequest }, MapToDto(request));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RequestResponseDto>> Update(int id, UpdateRequestDto dto)
        {
            var request = await _context.Requests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.IdRequest == id);

            if (request == null) return NotFound();
            if (!HasAccessToRequest(request)) return Forbid();

            var userRole = GetCurrentUserRole();

            if (userRole == "Мастер" || userRole == "Master")
            {
                request.Status = dto.Status ?? request.Status;
                request.Comment = dto.Comment ?? request.Comment;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(dto.Address)) request.Address = dto.Address;
                if (dto.CountersNumber > 0) request.CountersNumber = dto.CountersNumber;
                request.Comment = dto.Comment;
                request.Master = dto.Master;
                if (!string.IsNullOrWhiteSpace(dto.Status)) request.Status = dto.Status;
            }

            await _context.SaveChangesAsync();
            return Ok(MapToDto(request));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var request = await _context.Requests.FindAsync(id);
            if (request == null) return NotFound();

            _context.Requests.Remove(request);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // === Вспомогательные методы ===

        private int GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        private string GetCurrentUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? "";
        }

        private string GetCurrentUserFullName()
        {
            return User.FindFirst(ClaimTypes.Name)?.Value ?? "";
        }

        private bool HasAccessToRequest(Request request)
        {
            var userRole = GetCurrentUserRole();
            var userId = GetCurrentUserId();

            return userRole switch
            {
                "Администратор" or "Administrator" => true,
                "Менеджер" or "Manager" => true,
                "Клиент" or "Client" => request.IdUser == userId,
                "Мастер" or "Master" => request.Master == GetCurrentUserFullName(),
                _ => false
            };
        }

        private static RequestResponseDto MapToDto(Request request)
        {
            return new RequestResponseDto
            {
                IdRequest = request.IdRequest,
                RequestDate = request.RequestDate,
                Address = request.Address,
                ClientName = request.User?.FullName ?? "Неизвестно",
                TelephoneNumber = request.TelephoneNumber,
                CountersNumber = request.CountersNumber,
                Comment = request.Comment,
                Master = request.Master ?? "Не назначен",
                Status = request.Status
            };
        }
    }
}