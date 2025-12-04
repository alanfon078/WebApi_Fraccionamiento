using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiSCAR.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApiSCAR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        private readonly FraccionamientoContext _context;

        public UsersController(FraccionamientoContext context)
        {
            _context = context;
        }

        // GET: api/TodoItems
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return await _context.User
                .Select(x =>  new User { 
                                        Id = x.Id,
                    Username = x.Username,
                    Password = x.Password,
                }
                )
                .ToListAsync();
        }

        public class LoginModel
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }

        // POST: api/Users/auth/login
        [HttpPost("auth/login")]
        public async Task<ActionResult<User>> Login([FromBody] LoginModel request)
        {
            var user = await _context.User
                .FirstOrDefaultAsync(u => u.Username == request.Username && u.Password == request.Password);

            if (user == null)
            { return Unauthorized(); }

            return Ok(new
            {
                Id = user.Id,
                Username = user.Username,
                Password = user.Password
            });
        }

        [HttpGet("api/Residentes")]
        public async Task<ActionResult<List<Invitado>>> GetInvitados([FromHeader] int xUserId)
        {
            if (xUserId == 0)
                return Unauthorized();

            return await _context.Invitados.Where(i => i.Id_Residente == xUserId).ToListAsync();
        }




        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<UsersController>
        [HttpPost]
        public void Post([FromBody] string value)
        {

        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value) { 
            var user = _context.User.Find(id);
            if (user != null)
            {
                user.Username = value;
                _context.SaveChanges();
            }
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var user = _context.User.Find(id);
            if (user != null)
            {
                _context.User.Remove(user);
                _context.SaveChanges();
            }
        }
    }
}
