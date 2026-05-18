using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CourseProject.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Users/masters
        [HttpGet("masters")]
        public async Task<ActionResult<List<MasterDto>>> GetMasters()
        {
            var masters = await _context.Users
                .Where(u => u.IdRole == 3) // IdRole = 3 — мастера
                .Select(u => new MasterDto
                {
                    Id = u.IdUser,
                    FullName = u.UserSurname + " " + u.UserName +
                              (string.IsNullOrEmpty(u.UserPatronymic) ? "" : " " + u.UserPatronymic)
                })
                .OrderBy(m => m.FullName)
                .ToListAsync();

            return Ok(masters);
        }

        // GET: api/Users/roles
        [HttpGet("roles")]
        public async Task<ActionResult<List<RoleDto>>> GetRoles()
        {
            var roles = await _context.Roles
                .Select(r => new RoleDto
                {
                    Id = r.IdRole,
                    Name = r.RoleName
                })
                .ToListAsync();

            return Ok(roles);
        }
    }

    public class MasterDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
    }

    public class RoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}