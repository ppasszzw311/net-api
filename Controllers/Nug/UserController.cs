using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NET_API.Data;
using NET_API.Dtos.Nug;
using NET_API.Models.Nug;

namespace NET_API.Controllers.Nug
{
    [ApiController]
    [Route("nug/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: nug/User
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
        {
            var users = await _context.NugUsers.ToListAsync();
            var userDtos = new List<UserDto>();
            foreach (var user in users)
            {
                userDtos.Add(new UserDto(user));
            }

            return Ok(userDtos);
        }
        
        // GET: nug/User/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUser(string id)
        {
            var user = await _context.NugUsers.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return NotFound();
            
            return new UserDto(user);
        }
        
        // POST: nug/User
        [HttpPost]
        public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserDto user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existUser = await _context.NugUsers.AnyAsync(u => u.Id == user.Id);
            if (existUser)
            {
                return Conflict(new { message = "使用者已存在" });
            }
            var createUser = new NugUser
            {
                Id = user.Id,
                Name = user.Name,
                Password = user.Password,
                Phone = user.Phone ?? string.Empty,
                Address = user.Address ?? string.Empty,
                IsActive = user.IsActive
            };
            _context.NugUsers.Add(createUser);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(
                nameof(GetUser),
                new { id = user.Id },
                user
                );
        }

        // PUT: nug/User/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUserDto user)
        {
            if (id != user.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingUser = await _context.NugUsers.FirstOrDefaultAsync(u => u.Id == id);
            if (existingUser == null) return NotFound();
            existingUser.Name = user.Name ?? existingUser.Name;
            existingUser.Phone = user.Phone ?? existingUser.Phone;
            existingUser.Address = user.Address ?? existingUser.Address;
            existingUser.IsActive = user.IsActive;
            try
            {
                _context.Entry(existingUser).State = EntityState.Modified;               
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
            {
                return NotFound();
            }
                throw;
            }
            return NoContent();
        }

    // DELETE: nug/User/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(string id)
    {
      var user = await _context.NugUsers.FirstOrDefaultAsync(u => u.Id == id);
      if (user == null)
      {
        return NotFound();
      }

      _context.NugUsers.Remove(user);
      await _context.SaveChangesAsync();

      return NoContent();
    }

    private bool UserExists(string id)
    {
      return _context.NugUsers.Any(e => e.Id == id);
    }
  }
}